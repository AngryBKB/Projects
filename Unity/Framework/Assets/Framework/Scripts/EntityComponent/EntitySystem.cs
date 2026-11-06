using System;
using System.Collections.Generic;
using Framework.Logger;
using Framework.Pool;

namespace Framework.EntityComponent
{
    public sealed class EntitySystem
    {
        private enum TickPhase
        {
            Update,
            LateUpdate,
            FixedUpdate,
        }

        public static readonly EntitySystem current = new EntitySystem();
        private readonly Dictionary<long, Entity> allEntities = new Dictionary<long, Entity>();
        private readonly Dictionary<long, ComponentBase> allComponents = new Dictionary<long, ComponentBase>();
        private readonly TickScheduler updateTicks = new TickScheduler();
        private readonly TickScheduler lateTicks = new TickScheduler();
        private readonly TickScheduler fixedTicks = new TickScheduler();

        public Entity Find(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return null;
            }

            var names = path.Split('/');
            var name = names[0];
            foreach (var entity in allEntities.Values)
            {
                if (entity.parent != null || entity.name != name)
                {
                    continue;
                }

                if (names.Length == 1)
                {
                    return entity;
                }

                var found = entity.Find(names, 1);
                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }

        internal void Create(Entity entity)
        {
            var id = ObjectID.Next();
            entity.instanceId = id;
            entity.entityState = EntityState.Activated;
            allEntities.Add(id, entity);
        }

        internal T CreateComponent<T>(Entity parent) where T : ComponentBase, new()
        {
            var component = new T();
            var id = ObjectID.Next();
            component.instanceId = id;
            component.entity = parent;
            allComponents.Add(id, component);
            parent.AttachComponent(component);

            Exception error = null;
            try
            {
                Awake(component);
            }
            catch (Exception exception)
            {
                error = exception;
            }

            try
            {
                Enable(component);
            }
            catch (Exception exception)
            {
                Capture(ref error, exception);
            }

            if (error != null)
            {
                throw error;
            }

            return component;
        }

        internal void Awake(ComponentBase component)
        {
            if (component == null || component.componentState != ComponentState.None)
            {
                return;
            }

            if (component.entity == null || !component.entity.active || component.entity.IsDead())
            {
                return;
            }

            component.componentState = ComponentState.Awake;
            if (component is IAwakeSystem awakeSystem)
            {
                awakeSystem.Awake();
            }
        }

        internal void Active(Entity entity)
        {
            if (entity == null || entity.IsDead())
            {
                return;
            }

            if (entity.entityState == EntityState.Activating || entity.entityState == EntityState.Deactivating)
            {
                return;
            }

            // Callbacks may change activeSelf or the parent before this pass finishes.
            // Settle again after the state is restored, so one re-entrant SetActive cannot leave active and activeSelf split.
            const int maxPasses = 8;
            Exception error = null;
            for (var pass = 0; pass < maxPasses; pass++)
            {
                if (entity.IsDead())
                {
                    break;
                }

                var desired = ComputeActive(entity);
                if (entity.active == desired)
                {
                    break;
                }

                entity.active = desired;
                entity.entityState = desired ? EntityState.Activating : EntityState.Deactivating;
                try
                {
                    ApplyActive(entity);
                }
                catch (Exception exception)
                {
                    Capture(ref error, exception);
                }
                finally
                {
                    if (entity.entityState == EntityState.Activating)
                    {
                        entity.entityState = EntityState.Activated;
                    }
                    else if (entity.entityState == EntityState.Deactivating)
                    {
                        entity.entityState = EntityState.Deactivated;
                    }
                }
            }

            if (!entity.IsDead() && ComputeActive(entity) != entity.active)
            {
                Log.ErrorFormat("Entity active state did not settle: {0}", entity);
            }

            if (error != null)
            {
                throw error;
            }
        }

        internal void Enable(ComponentBase component)
        {
            if (component == null || component.entity == null || component.entity.IsDead())
            {
                return;
            }

            if (component.componentState == ComponentState.Destroyed)
            {
                return;
            }

            var state = component.componentState;
            if (state != ComponentState.Awake && state != ComponentState.Disabled && state != ComponentState.Enabled)
            {
                return;
            }

            if (!component.enabled || !component.entity.active)
            {
                return;
            }

            if (state != ComponentState.Enabled)
            {
                component.componentState = ComponentState.Enabled;
                try
                {
                    if (component is IEnableSystem enableSystem)
                    {
                        enableSystem.OnEnable();
                    }
                }
                finally
                {
                    if (component.componentState == ComponentState.Enabled
                        && component.enabled
                        && component.entity != null
                        && component.entity.active
                        && !component.entity.IsDead())
                    {
                        RegisterTicks(component);
                    }
                }

                return;
            }

            RegisterTicks(component);
        }

        internal void Disable(ComponentBase component)
        {
            if (component == null || component.componentState != ComponentState.Enabled)
            {
                return;
            }

            component.componentState = ComponentState.Disabled;
            UnregisterTicks(component);
            if (component is IDisableSystem disableSystem)
            {
                disableSystem.OnDisable();
            }
        }

        public void Update()
        {
            updateTicks.Tick(this, TickPhase.Update);
        }

        public void LateUpdate()
        {
            lateTicks.Tick(this, TickPhase.LateUpdate);
        }

        public void FixedUpdate()
        {
            fixedTicks.Tick(this, TickPhase.FixedUpdate);
        }

        public void Destroy()
        {
            var entities = ListPool<Entity>.Get();
            try
            {
                foreach (var entity in allEntities.Values)
                {
                    if (entity.parent == null)
                    {
                        entities.Add(entity);
                    }
                }

                for (var i = 0; i < entities.Count; i++)
                {
                    try
                    {
                        Destroy(entities[i]);
                    }
                    catch (Exception exception)
                    {
                        Log.Exception(exception);
                    }
                }
            }
            finally
            {
                ListPool<Entity>.Release(entities);
            }
        }

        internal void Destroy(Entity entity)
        {
            if (entity == null || entity.IsDead())
            {
                return;
            }

            if (entity.active || entity.activeSelf)
            {
                entity.activeSelf = false;
                try
                {
                    Active(entity);
                }
                catch (Exception exception)
                {
                    Log.Exception(exception);
                }

                if (entity.IsDead())
                {
                    return;
                }
            }

            var id = entity.instanceId;
            entity.entityState = EntityState.Destroying;
            try
            {
                DestroyChildren(entity);
                DestroyComponents(entity);
            }
            finally
            {
                allEntities.Remove(id);
                if (entity.parent != null)
                {
                    entity.parent.RemoveChild(id);
                }

                entity.Destroy();
                entity.entityState = EntityState.Destroyed;
            }
        }

        internal void Destroy(ComponentBase component)
        {
            if (component == null || component.componentState == ComponentState.Destroyed)
            {
                return;
            }

            var previous = component.componentState;
            try
            {
                if (previous == ComponentState.Enabled)
                {
                    Disable(component);
                }
            }
            finally
            {
                try
                {
                    if (component.componentState != ComponentState.Destroyed)
                    {
                        var notify = previous != ComponentState.None && previous != ComponentState.Destroyed;
                        component.componentState = ComponentState.Destroyed;
                        if (notify && component is IDestroySystem destroySystem)
                        {
                            destroySystem.OnDestroy();
                        }
                    }
                }
                finally
                {
                    UnregisterTicks(component);
                    var id = component.instanceId;
                    if (component.entity != null)
                    {
                        component.entity.RemoveComponent(id);
                    }

                    allComponents.Remove(id);
                    component.Destroy();
                    component.componentState = ComponentState.Destroyed;
                }
            }
        }

        private void ApplyActive(Entity entity)
        {
            if (entity.IsDead())
            {
                return;
            }

            var components = ListPool<ComponentBase>.Get();
            Exception error = null;
            try
            {
                entity.GetComponents(components);
                for (var i = 0; i < components.Count; i++)
                {
                    if (entity.IsDead())
                    {
                        break;
                    }

                    var component = components[i];
                    if (component == null || component.componentState == ComponentState.Destroyed)
                    {
                        continue;
                    }

                    try
                    {
                        if (entity.active)
                        {
                            try
                            {
                                Awake(component);
                            }
                            catch (Exception exception)
                            {
                                Capture(ref error, exception);
                            }

                            Enable(component);
                        }
                        else
                        {
                            Disable(component);
                        }
                    }
                    catch (Exception exception)
                    {
                        Capture(ref error, exception);
                    }
                }
            }
            finally
            {
                ListPool<ComponentBase>.Release(components);
            }

            if (entity.IsDead())
            {
                if (error != null)
                {
                    throw error;
                }

                return;
            }

            var children = ListPool<Entity>.Get();
            try
            {
                entity.GetChildren(children);
                for (var i = 0; i < children.Count; i++)
                {
                    if (entity.IsDead())
                    {
                        break;
                    }

                    try
                    {
                        Active(children[i]);
                    }
                    catch (Exception exception)
                    {
                        Capture(ref error, exception);
                    }
                }
            }
            finally
            {
                ListPool<Entity>.Release(children);
            }

            if (error != null)
            {
                throw error;
            }
        }

        private void DestroyChildren(Entity entity)
        {
            var children = ListPool<Entity>.Get();
            try
            {
                entity.GetChildren(children);
                for (var i = 0; i < children.Count; i++)
                {
                    try
                    {
                        Destroy(children[i]);
                    }
                    catch (Exception exception)
                    {
                        Log.Exception(exception);
                    }
                }
            }
            finally
            {
                ListPool<Entity>.Release(children);
            }
        }

        private void DestroyComponents(Entity entity)
        {
            var components = ListPool<ComponentBase>.Get();
            try
            {
                entity.GetComponents(components);
                for (var i = 0; i < components.Count; i++)
                {
                    try
                    {
                        Destroy(components[i]);
                    }
                    catch (Exception exception)
                    {
                        Log.Exception(exception);
                    }
                }
            }
            finally
            {
                ListPool<ComponentBase>.Release(components);
            }
        }

        private static void Capture(ref Exception error, Exception exception)
        {
            if (error == null)
            {
                error = exception;
            }
            else
            {
                Log.Exception(exception);
            }
        }

        private static bool ComputeActive(Entity entity)
        {
            if (!entity.activeSelf)
            {
                return false;
            }

            var parent = entity.parent;
            return parent == null || parent.active;
        }

        private void RegisterTicks(ComponentBase component)
        {
            var id = component.instanceId;
            if (id == 0)
            {
                return;
            }

            if (component is IUpdateSystem)
            {
                updateTicks.Add(id);
            }

            if (component is ILateUpdateSystem)
            {
                lateTicks.Add(id);
            }

            if (component is IFixedUpdateSystem)
            {
                fixedTicks.Add(id);
            }
        }

        private void UnregisterTicks(ComponentBase component)
        {
            var id = component.instanceId;
            if (id == 0)
            {
                return;
            }

            updateTicks.Remove(id);
            lateTicks.Remove(id);
            fixedTicks.Remove(id);
        }

        private bool TryGetTickComponent(long id, out ComponentBase component)
        {
            if (!allComponents.TryGetValue(id, out component))
            {
                return false;
            }

            var owner = component.entity;
            if (!component.enabled
                || component.componentState != ComponentState.Enabled
                || owner == null
                || !owner.active
                || owner.IsDead())
            {
                component = null;
                return false;
            }

            return true;
        }

        private static void InvokeTick(TickPhase phase, ComponentBase component)
        {
            switch (phase)
            {
                case TickPhase.Update:
                    ((IUpdateSystem)component).Update();
                    break;
                case TickPhase.LateUpdate:
                    ((ILateUpdateSystem)component).LateUpdate();
                    break;
                case TickPhase.FixedUpdate:
                    ((IFixedUpdateSystem)component).FixedUpdate();
                    break;
            }
        }

        /// <summary>
        /// Each id occupies one slot. Removals during a tick leave a tombstone so the same id cannot be queued twice.
        /// The list is not rebuilt unless a tombstone exists, and an exception does not drop the remaining ids.
        /// </summary>
        private sealed class TickScheduler
        {
            private readonly List<long> ids = new List<long>();
            private readonly Dictionary<long, int> slots = new Dictionary<long, int>();
            private bool ticking;
            private bool dirty;

            public void Add(long id)
            {
                if (id == 0)
                {
                    return;
                }

                if (slots.TryGetValue(id, out var slot))
                {
                    if (slot < 0)
                    {
                        slots[id] = ~slot;
                    }

                    return;
                }

                slots.Add(id, ids.Count);
                ids.Add(id);
            }

            public void Remove(long id)
            {
                if (!slots.TryGetValue(id, out var slot) || slot < 0)
                {
                    return;
                }

                if (ticking)
                {
                    slots[id] = ~slot;
                    dirty = true;
                    return;
                }

                RemoveAt(slot);
            }

            public void Tick(EntitySystem system, TickPhase phase)
            {
                if (ticking)
                {
                    Log.Error("Nested entity component tick was ignored.");
                    return;
                }

                ticking = true;
                dirty = false;
                var count = ids.Count;
                try
                {
                    for (var i = 0; i < count; i++)
                    {
                        var id = ids[i];
                        if (!slots.TryGetValue(id, out var slot) || slot != i)
                        {
                            continue;
                        }

                        if (!system.TryGetTickComponent(id, out var component))
                        {
                            Remove(id);
                            continue;
                        }

                        InvokeTick(phase, component);
                    }
                }
                finally
                {
                    ticking = false;
                    if (dirty)
                    {
                        Compact();
                    }
                }
            }

            private void RemoveAt(int slot)
            {
                var last = ids.Count - 1;
                var id = ids[slot];
                if (slot != last)
                {
                    var moved = ids[last];
                    ids[slot] = moved;
                    slots[moved] = slot;
                }

                ids.RemoveAt(last);
                slots.Remove(id);
            }

            private void Compact()
            {
                var write = 0;
                for (var i = 0; i < ids.Count; i++)
                {
                    var id = ids[i];
                    if (slots.TryGetValue(id, out var slot) && slot == i)
                    {
                        ids[write] = id;
                        slots[id] = write;
                        write++;
                    }
                    else
                    {
                        slots.Remove(id);
                    }
                }

                if (write < ids.Count)
                {
                    ids.RemoveRange(write, ids.Count - write);
                }

                dirty = false;
            }
        }
    }
}
