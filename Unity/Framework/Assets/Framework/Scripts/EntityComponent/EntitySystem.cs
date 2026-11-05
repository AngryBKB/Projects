using System.Collections.Generic;
using Framework.Pool;

namespace Framework.EntityComponent
{
    public sealed class EntitySystem
    {
        public static readonly EntitySystem current = new EntitySystem();
        private readonly Dictionary<long, Entity> allEntities = new Dictionary<long, Entity>();
        private readonly Dictionary<long, ComponentBase> allComponents = new Dictionary<long, ComponentBase>();
        private Queue<long> updateComponents = new Queue<long>();
        private Queue<long> lateUpdateComponents = new Queue<long>();
        private Queue<long> fixedUpdateComponents = new Queue<long>();

        private Queue<long> cache = new Queue<long>();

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
                if (entity.parent == null && entity.name == name)
                {
                    return entity.Find(names, 1);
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

        internal T Create<T>(Entity parent) where T : ComponentBase, new()
        {
            var component = new T();
            var id = ObjectID.Next();
            component.instanceId = id;
            component.entity = parent;
            allComponents.Add(id, component);

            Awake(component);
            Enable(component);
            return component;
        }

        internal void Awake(ComponentBase component)
        {
            var state = component.componentState;
            if (state != ComponentState.None)
            {
                //UnityEngine.Debug.LogError(state);
                return;
            }
            
            if (!component.entity.active)
            {
                return;
            }

            component.componentState = ComponentState.Awaked;
            if (component is IAwakeSystem awakeSystem)
            {
                awakeSystem.Awake();
            }
        }

        internal void Active(Entity entity)
        {
            if (entity.entityState == EntityState.Activating || entity.entityState == EntityState.Deactivating)
            {
                //UnityEngine.Debug.LogError(entity.entityState);
                return;
            }

            bool active;
            if (entity.activeSelf == false)
            {
                active = false;
            }
            else
            {
                var p = entity.parent;
                if (p == null)
                {
                    active = true;
                }
                else
                {
                    active = p.active;
                }
            }

            if (entity.active != active)
            {
                entity.active = active;
                if (active)
                {
                    entity.entityState = EntityState.Activating;
                }
                else
                {
                    entity.entityState = EntityState.Deactivating;
                }
                
                var components = ListPool<ComponentBase>.Get();
                entity.GetComponents(components);
                foreach (var component in components)
                {
                    if (entity.active)
                    {
                        Awake(component);
                        Enable(component);
                    }
                    else
                    {
                        Disable(component);
                    }
                }
                
                ListPool<ComponentBase>.Release(components);
                
                var children = ListPool<Entity>.Get();
                entity.GetChildren(children);
                foreach (var child in children)
                {
                    Active(child);
                }

                ListPool<Entity>.Release(children);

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
        
        internal void Enable(ComponentBase component)
        {
            var state = component.componentState;
            if (state != ComponentState.Awaked && state != ComponentState.Disabled)
            {
                //UnityEngine.Debug.LogError(state);
                return;
            }

            if (!component.enabled || !component.entity.active)
            {
                return;
            }

            component.componentState = ComponentState.Enabled;
            var id = component.instanceId;
            if (component is IEnableSystem enableSystem)
            {
                enableSystem.OnEnable();
            }
            
            if (component is IUpdateSystem)
            {
                if (!updateComponents.Contains(id))
                {
                    updateComponents.Enqueue(id);
                }
            }

            if (component is ILateUpdateSystem)
            {
                if (!lateUpdateComponents.Contains(id))
                {
                    lateUpdateComponents.Enqueue(id);
                }
            }

            if (component is IFixedUpdateSystem)
            {
                if (!fixedUpdateComponents.Contains(id))
                {
                    fixedUpdateComponents.Enqueue(id);
                }
            }
        }
        
        internal void Disable(ComponentBase component)
        {
            var state = component.componentState;
            if (state != ComponentState.Enabled)
            {
                //UnityEngine.Debug.LogError(state);
                return;
            }

            component.componentState = ComponentState.Disabled;
            if (component is IDisableSystem disableSystem)
            {
                disableSystem.OnDisable();
            }
        }

        public void Update()
        {
            cache.Clear();
            while (updateComponents.Count > 0)
            {
                var update = updateComponents.Dequeue();
                
                if (!allComponents.TryGetValue(update, out var component))
                {
                    continue;
                }

                if (!component.enabled || !component.entity.active)
                {
                    continue;
                }

                cache.Enqueue(update);
                ((IUpdateSystem)component).Update();
            }

            (updateComponents, cache) = (cache, updateComponents);
        }
        
        public void LateUpdate()
        {
            cache.Clear();
            while (lateUpdateComponents.Count > 0)
            {
                var update = lateUpdateComponents.Dequeue();
                
                if (!allComponents.TryGetValue(update, out var component))
                {
                    continue;
                }

                if (!component.enabled || !component.entity.active)
                {
                    continue;
                }

                cache.Enqueue(update);
                ((ILateUpdateSystem)component).LateUpdate();
            }

            (lateUpdateComponents, cache) = (cache, lateUpdateComponents);
        }
        
        public void FixedUpdate()
        {
            cache.Clear();
            while (fixedUpdateComponents.Count > 0)
            {
                var update = fixedUpdateComponents.Dequeue();
                
                if (!allComponents.TryGetValue(update, out var component))
                {
                    continue;
                }

                if (!component.enabled || !component.entity.active)
                {
                    continue;
                }

                cache.Enqueue(update);
                ((IFixedUpdateSystem)component).FixedUpdate();
            }

            (fixedUpdateComponents, cache) = (cache, fixedUpdateComponents);
        }

        public void Destroy()
        {
            var entities = ListPool<Entity>.Get();
            foreach (var entity in allEntities.Values)
            {
                if (entity.parent == null)
                {
                    entities.Add(entity);
                }
            }

            foreach (var entity in entities)
            {
                Destroy(entity);
            }
            
            ListPool<Entity>.Release(entities);
        }

        internal void Destroy(Entity entity)
        {
            var state = entity.entityState;
            if (state == EntityState.Destroying || state == EntityState.Destroyed)
            {
                //UnityEngine.Debug.LogError(state);
                return;
            }

            entity.entityState = EntityState.Destroying;
            
            var childs = ListPool<Entity>.Get();
            entity.GetChildren(childs);
            foreach (var child in childs)
            {
                Destroy(child);
            }

            ListPool<Entity>.Release(childs);

            var components = ListPool<ComponentBase>.Get();
            entity.GetComponents(components);
            foreach (var component in components)
            {
                Destroy(component);
            }

            ListPool<ComponentBase>.Release(components);

            var id = entity.instanceId;
            allEntities.Remove(id);

            if (entity.parent != null)
            {
                entity.parent.RemoveChild(id);
            }
            
            entity.Destroy();
            entity.entityState = EntityState.Destroyed;
        }

        internal void Destroy(ComponentBase component)
        {
            var state = component.componentState;
            if (state == ComponentState.Destroyed)
            {
                //UnityEngine.Debug.LogError(state);
                return;
            }

            if (state == ComponentState.Enabled)
            {
                Disable(component);
            }
            
            component.componentState = ComponentState.Destroyed;
            if (state != ComponentState.None)
            {
                if (component is IDestroySystem destroySystem)
                {
                    destroySystem.OnDestroy();
                }
            }

            var id = component.instanceId;
            component.entity.RemoveComponent(id);
            allComponents.Remove(id);

            component.Destroy();
        }
    }
}