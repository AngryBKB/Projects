using System;
using System.Collections.Generic;

namespace Framework.Entity
{
    public class EventSystem
    {
        public static readonly EventSystem current = new EventSystem();
        private readonly Dictionary<long, Entity> allEntities = new Dictionary<long, Entity>();
        private readonly Dictionary<long, ComponentBase> allComponents = new Dictionary<long, ComponentBase>();
        private Queue<long> updateCompnents = new Queue<long>();
        private readonly HashSet<long> awakedComponents = new HashSet<long>();
        private readonly HashSet<long> enabledComponents = new HashSet<long>();

        private Queue<long> cache = new Queue<long>();

        // public void AddTypes(List<Type> types)
        // {
        //     var t = typeof(SystemAttribute);
        //     foreach (var type in types)
        //     {
        //         var attributes = type.GetCustomAttributes(t, true);
        //         if (attributes.Length == 0)
        //         {
        //             continue;
        //         }
        //         
        //         foreach (SystemAttribute attribute in attributes)
        //         {
        //             if (attribute == null)
        //             {
        //                 continue;
        //             }
        //         }
        //     }
        // }

        internal Entity Find(string name)
        {
            foreach (var entity in allEntities.Values)
            {
                if (entity.name == name)
                {
                    return entity;
                }
            }

            return null;
        }

        internal void Awake(ComponentBase component)
        {
            if (component.isDisposed || !component.entity.active)
            {
                return;
            }

            var id = component.instanceId;
            if (awakedComponents.Contains(id))
            {
                return;
            }
            
            if (component is IAwakeSystem awakeSystem)
            {
                awakeSystem.Awake();
                awakedComponents.Add(component.instanceId);
            }
        }
        
        internal void Enable(ComponentBase component)
        {
            if (component.isDisposed)
            {
                return;
            }

            if (!component.enalbe || !component.entity.active)
            {
                return;
            }

            var id = component.instanceId;
            if (enabledComponents.Contains(id))
            {
                return;
            }
            
            if (component is IEnableSystem enableSystem)
            {
                enableSystem.OnEnable();
                enabledComponents.Add(id);
            }
            
            if (component is IUpdateSystem)
            {
                updateCompnents.Enqueue(component.instanceId);
            }
        }
        
        internal void Disable(ComponentBase component)
        {
            if (component.isDisposed)
            {
                return;
            }

            var id = component.instanceId;
            if (enabledComponents.Contains(id))
            {
                if (component is IDisableSystem disableSystem)
                {
                    disableSystem.OnDisable();
                }
                
                enabledComponents.Remove(id);
            }
        }

        public void Update(float deltaTime)
        {
            cache.Clear();
            while (updateCompnents.Count > 0)
            {
                var update = updateCompnents.Dequeue();
                
                if (!allComponents.TryGetValue(update, out var component))
                {
                    continue;
                }

                if (!component.enalbe || !component.entity.active)
                {
                    continue;
                }

                cache.Enqueue(update);
                if (component is IUpdateSystem updateSystem)
                {
                    updateSystem.Update(deltaTime);
                }
            }

            var temp = updateCompnents;
            updateCompnents = cache;
            cache = temp;
        }
        
        internal void Destroy(Entity entity)
        {
            if (entity.isDisposed)
            {
                return;
            }
            
            var components = ListPool<ComponentBase>.Get();
            entity.GetComponents(components);
            foreach (var component in components)
            {
                Destroy(component);
            }

            ListPool<ComponentBase>.Release(components);

            var childs = ListPool<Entity>.Get();
            entity.GetChilds(childs);
            foreach (var child in childs)
            {
                Destroy(child);
            }

            ListPool<Entity>.Release(childs);

            entity.Destroy();
            allEntities.Remove(entity.instanceId);
        }

        internal void Destroy(ComponentBase component)
        {
            if (component.isDisposed)
            {
                return;
            }

            var id = component.instanceId;
            if (awakedComponents.Contains(id))
            {
                if (component is IDestroySystem destroySystem)
                {
                    destroySystem.OnDestroy();
                }
                
                awakedComponents.Remove(id);
            }

            component.entity.RemoveComponent(id);
            component.Destroy();
            allComponents.Remove(id);
        }

        internal void Active(Entity entity)
        {
            if (entity.activeSelf == false)
            {
                entity.active = false;
            }
            else
            {
                var p = entity.parent;
                if (p == null)
                {
                    entity.active = true;
                }
                else
                {
                    entity.active = p.active;
                }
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

            var childs = ListPool<Entity>.Get();
            entity.GetChilds(childs);
            foreach (var child in childs)
            {
                Active(child);
            }

            ListPool<Entity>.Release(childs);
        }

        public T Create<T>(Entity parent) where T : ComponentBase, new()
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

        public void Create(Entity entity)
        {
            var id = ObjectID.Next();
            entity.instanceId = id;
            allEntities.Add(id, entity);
        }
    }
}