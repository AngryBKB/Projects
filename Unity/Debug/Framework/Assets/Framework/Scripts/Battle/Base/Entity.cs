using System.Collections.Generic;
using System.Linq;

namespace Framework.Battle
{
    public partial class Entity : Object
    {
        private Entity parent;
        private readonly List<Entity> childs = new List<Entity>();
        private readonly List<Component> components = new List<Component>();

        #region parent & child

        public int childCount
        {
            get { return childs.Count; }
        }

        public Entity GetChild(int index)
        {
            if (index >= 0 && index < childs.Count)
            {
                return childs[index];
            }

            return null;
        }

        public void SetParent(Entity entity)
        {
            if (parent == entity)
            {
                return;
            }
            
            parent?.DetachChild(this);
            parent = entity;
            parent?.AttachChild(this);
        }

        public Entity GetParent()
        {
            return parent;
        }

        public T GetParent<T>() where T : Entity
        {
            return parent as T;
        }

        private void AttachChild(Entity child)
        {
            childs.Add(child);
            OnAttachChild(child);
        }

        protected virtual void OnAttachChild(Entity child)
        {
            
        }

        private void DetachChild(Entity child)
        {
            childs.Remove(child);
            OnDetachChild(child);
        }

        protected virtual void OnDetachChild(Entity child)
        {
            
        }

        #endregion

        #region components

        // public T AddComponent<T>() where T : Component, new()
        // {
        //     var component = Create<T>(this);
        //     components.Add(component);
        //     return component;
        // }
        //
        // public bool RemoveComponent(Component component)
        // {
        //     Destroy(component);
        //     return components.Remove(component);
        // }

        public T GetComponent<T>() where T : Component
        {
            foreach (var component in components)
            {
                if (component is T t)
                {
                    return t;
                }
            }

            return null;
        }

        #endregion
    }

    public partial class Entity
    {
        public static T Create<T>() where T : Entity, new()
        {
            var obj = new T();
            objects.Add(obj);
            obj.OnAwake();
            return obj;
        }
    }
}