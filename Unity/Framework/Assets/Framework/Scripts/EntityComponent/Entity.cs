using System.Collections.Generic;
using System.Text;
using Framework.Logger;

namespace Framework.EntityComponent
{
    public class Entity : ObjectBase
    {
        private string entityName;
        public Entity parent { get; private set; }
        private Dictionary<long, Entity> children;
        private Dictionary<long, ComponentBase> components;

        public override string name
        {
            get
            {
                return entityName;
            }
            set
            {
                entityName = value;
            }
        }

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

        public int childCount
        {
            get
            {
                if (children == null)
                {
                    return 0;
                }
                
                return children.Count;
            }
        }

        internal EntityState entityState = EntityState.None;

        public Entity() : this(nameof(Entity), null)
        {
            
        }

        public Entity(string name) : this(name, null)
        {

        }

        public Entity(Entity parent) : this(nameof(Entity), parent)
        {

        }

        public Entity(string name, Entity parent)
        {
            entityName = name;
            active = true;
            activeSelf = true;
            EntitySystem.current.Create(this);

            if (parent != null)
            {
                SetParentInternal(parent);
            }
        }

        public Entity Find(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return null;
            }

            var names = path.Split('/');
            return Find(names, 0);
        }

        internal Entity Find(string[] names, int index)
        {
            if (index < names.Length)
            {
                var child = GetChild(names[index]);
                if (child != null)
                {
                    if (index == names.Length - 1)
                    {
                        return child;
                    }

                    return child.Find(names, index + 1);
                }
            }
            
            return default;
        }

        public bool HasChild(Entity entity)
        {
            if (entity != null && children != null)
            {
                if (children.ContainsKey(entity.instanceId))
                {
                    return true;
                }

                foreach (var child in children.Values)
                {
                    if (child.HasChild(entity))
                    {
                        return true;
                    }
                }
            }

            return false;
        }
        
        public void SetParent(Entity newParent)
        {
            if (IsDead())
            {
                Log.ErrorFormat("SetParent on destroyed entity {0}", this);
                return;
            }

            if (newParent != null && newParent.IsDead())
            {
                Log.ErrorFormat("SetParent target is destroyed. child:{0} parent:{1}", this, newParent);
                return;
            }

            if (newParent == parent || newParent == this)
            {
                return;
            }

            if (HasChild(newParent))
            {
                Log.ErrorFormat("SetParent: child is parent's ancestor. child:{0} parent:{1}", this, newParent);
                return;
            }
            
            if (parent != null)
            {
                parent.RemoveChild(instanceId);
            }

            SetParentInternal(newParent);
        }

        private void SetParentInternal(Entity newParent)
        {
            if (newParent != null && newParent.IsDead())
            {
                Log.ErrorFormat("SetParent target is destroyed. child:{0} parent:{1}", this, newParent);
                newParent = null;
            }

            parent = newParent;
            if (parent != null)
            {
                parent.AddChild(this);
            }

            EntitySystem.current.Active(this);
        }

        public void SetActive(bool value)
        {
            if (IsDead())
            {
                Log.ErrorFormat("SetActive on destroyed entity {0}", this);
                return;
            }

            activeSelf = value;
            EntitySystem.current.Active(this);
        }

        internal bool IsDead()
        {
            return entityState == EntityState.Destroying || entityState == EntityState.Destroyed;
        }

        private void AddChild(Entity entity)
        {
            if (entity == null)
            {
                return;
            }
            
            if (children == null)
            {
                children = new Dictionary<long, Entity>();
            }

            var id = entity.instanceId;
            if (!children.ContainsKey(id))
            {
                children.Add(id, entity);
            }
        }

        public Entity GetChild(string childName)
        {
            if (children != null)
            {
                foreach (var child in children.Values)
                {
                    if (child.name == childName)
                    {
                        return child;
                    }
                }
            }

            return null;
        }

        public T GetChild<T>() where T : Entity
        {
            if (children != null)
            {
                foreach (var child in children.Values)
                {
                    if (child is T t)
                    {
                        return t;
                    }
                }
            }

            
            return default;
        }
        
        public void GetChildren(List<Entity> list)
        {
            list.Clear();
            if (children == null)
            {
                return;
            }
            
            foreach (var child in children.Values)
            {
                list.Add(child);
            }
        }

        public T[] GetChildren<T>() where T : Entity
        {
            var lists = new List<T>();
            GetChildren(lists);

            return lists.ToArray();
        }

        public void GetChildren<T>(List<T> list) where T : Entity
        {
            list.Clear();
            if (children == null)
            {
                return;
            }
            
            foreach (var child in children.Values)
            {
                if (child is T t)
                {
                    list.Add(t);
                }
            }
        }

        internal void RemoveChild(long id)
        {
            if (children == null)
            {
                return;
            }
            
            if (children.TryGetValue(id, out var child))
            {
                child.parent = null;
                children.Remove(id);
            }
        }

        public T AddComponent<T>() where T : ComponentBase, new()
        {
            if (IsDead())
            {
                Log.ErrorFormat("AddComponent<{0}> on destroyed entity {1}", typeof(T).Name, this);
                return null;
            }

            return EntitySystem.current.CreateComponent<T>(this);
        }

        internal void AttachComponent(ComponentBase component)
        {
            if (components == null)
            {
                components = new Dictionary<long, ComponentBase>();
            }

            components.Add(component.instanceId, component);
        }

        public T GetComponent<T>()
        {
            if (components == null)
            {
                return default;
            }
            
            foreach (var component in components.Values)
            {
                if (component is T t)
                {
                    return t;
                }
            }
            
            return default;
        }

        public T GetComponentInChildren<T>()
        {
            return GetComponentInChildren<T>(false);
        }
        
        public T GetComponentInChildren<T>(bool includeInactive)
        {
            var component = GetComponent<T>();
            if (component != null)
            {
                return component;
            }

            if (children != null)
            {
                foreach (var child in children.Values)
                {
                    if (!includeInactive && !child.active)
                    {
                        continue;
                    }

                    component = child.GetComponentInChildren<T>(includeInactive);
                    if (component != null)
                    {
                        return component;
                    }
                }
            }
            
            return default;
        }
        
        public T GetComponentInParent<T>()
        {
            return GetComponentInParent<T>(false);
        }

        public T GetComponentInParent<T>(bool includeInactive)
        {
            var curr = this;
            while (curr != null)
            {
                if (includeInactive || curr.active)
                {
                    var component = curr.GetComponent<T>();
                    if (component != null)
                    {
                        return component;
                    }
                }
                
                curr = curr.parent;
            }
            
            return default;
        }
        
        public void GetComponents<T>(List<T> list)
        {
            list.Clear();
            if (components == null)
            {
                return;
            }
            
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
            list.Clear();
            if (components == null)
            {
                return;
            }
            
            foreach (var component in components.Values)
            {
                list.Add(component);
            }
        }

        internal void RemoveComponent(long id)
        {
            if (components == null)
            {
                return;
            }
            
            components.Remove(id);
        }

        internal override void Destroy()
        {
            parent = null;
            children = null;
            components = null;
            base.Destroy();
        }

        public override string ToString()
        {
            var stringBuilder = new StringBuilder();
            var curr = this;
            while (curr != null)
            {
                if (curr != this)
                {
                    stringBuilder.Insert(0, "/");
                }
                
                stringBuilder.Insert(0, curr.name);
                curr = curr.parent;
            }

            stringBuilder.AppendFormat("(active:{0} activeSelf:{1})", active, activeSelf);
            return stringBuilder.ToString();
        }
    }
}