using System.Collections.Generic;

namespace Framework.Entity
{
    public class Entity : ObjectBase
    {
        public Entity parent { get; private set; }
        private Dictionary<long, Entity> childs;
        private readonly Dictionary<long, ComponentBase> components = new Dictionary<long, ComponentBase>();
        
        public bool active
        {
            get;
            internal set;
        }

        public bool activeSelf
        {
            get;
            internal set;
        }

        public Entity() : this(null)
        {
            
        }

        public Entity(string name) : base(name)
        {
            active = true;
            activeSelf = true;
            EventSystem.current.Create(this);
        }

        public static Entity Find(string name)
        {
            return EventSystem.current.Find(name);
        }

        public void SetParent(Entity p)
        {
            if (p == parent)
            {
                return;
            }
            
            if (parent != null)
            {
                parent.RemoveChild(instanceId);
            }
            
            parent = p;
            if (parent != null)
            {
                parent.AddChild(this);
            }
            
            EventSystem.current.Active(this);
        }

        public void SetActive(bool a)
        {
            if (activeSelf == a)
            {
                return;
            }

            activeSelf = a;
            EventSystem.current.Active(this);
        }

        public void AddChild(Entity entity)
        {
            if (entity == null)
            {
                return;
            }
            
            if (childs == null)
            {
                childs = new Dictionary<long, Entity>();
            }

            var id = entity.instanceId;
            if (!childs.ContainsKey(id))
            {
                childs.Add(id, entity);
            }
        }

        public void RemoveChild(Entity entity)
        {
            if (entity == null || childs == null)
            {
                return;
            }

            var id = entity.instanceId;
            if (childs.TryGetValue(id, out var child))
            {
                child.parent = null;
                childs.Remove(id);
            }
        }
        
        internal void RemoveChild(long id)
        {
            if (childs == null)
            {
                return;
            }
            
            if (childs.TryGetValue(id, out var child))
            {
                child.parent = null;
                childs.Remove(id);
            }
        }

        public T AddComponent<T>() where T : ComponentBase, new()
        {
            var t = EventSystem.current.Create<T>(this);
            components.Add(t.instanceId, t);
            
            return t;
        }

        public T GetComponent<T>()
        {
            foreach (var component in components.Values)
            {
                if (component is T t)
                {
                    return t;
                }
            }
            
            return default;
        }

        public void GetComponents<T>(List<T> list)
        {
            foreach (var component in components.Values)
            {
                if (component is T t)
                {
                    list.Add(t);
                }
            }
        }
        
        public void GetComponents(List<ComponentBase> list)
        {
            foreach (var component in components.Values)
            {
                list.Add(component);
            }
        }

        internal void RemoveComponent(long id)
        {
            components.Remove(id);
        }

        public void GetChilds(List<Entity> list)
        {
            if (childs == null)
            {
                return;
            }
            
            foreach (var child in childs.Values)
            {
                list.Add(child);
            }
        }

        internal override void Destroy()
        {
            parent = null;
            components.Clear();
            base.Destroy();
        }
    }
}