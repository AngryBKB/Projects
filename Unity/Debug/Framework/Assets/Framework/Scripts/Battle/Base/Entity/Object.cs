using System;
using System.Collections.Generic;

namespace Framework.Battle
{
    public partial class Object
    {
        public string name = "Object";
        public bool destroyed { get; private set; }

        private Object parent;

        public Object Parent
        {
            get { return parent;}
            set { SetParent(value); }
        }
        
        private readonly List<Object> childs = new List<Object>();

        #region life cycle
        
        protected virtual void OnAwake()
        {
            
        }

        protected virtual void OnUpdate()
        {
            
        }

        protected virtual void OnDestroy()
        {
   
        }
        
        #endregion
        
        #region parent & child

        public int childCount
        {
            get { return childs.Count; }
        }

        public Object GetChild(int index)
        {
            return childs[index];
        }

        public T GetParent<T>() where T : Object
        {
            return parent as T;
        }

        public T GetChild<T>() where T : Object
        {
            foreach (var child in childs)
            {
                if (child is T c)
                {
                    return c;
                }
            }
            
            return null;
        }

        public List<T> GetChilds<T>() where T : Object
        {
            List<T> results = new List<T>();
            foreach (var child in childs)
            {
                if (child is T c)
                {
                    results.Add(c);
                }
            }

            return results;
        }

        public void SetParent(Object p)
        {
            if (SetParent_Internal(p))
            {
                OnSetParent();
            }
        }

        public bool SetParent_Internal(Object p)
        {
            if (destroyed || parent == p)
            {
                return false;
            }

            if (p != null && p.destroyed)
            {
                p = null;
            }
            
            parent?.DetachChild_Internal(this);
            p?.AttachChild_Internal(this);
            
            return true;
        }

        protected virtual void OnSetParent()
        {
            
        }

        public void AttachChild(Object child)
        {
            if (AttachChild_Internal(child))
            {
                child.OnSetParent();
            }
        }

        private bool AttachChild_Internal(Object child)
        {
            if (childs.IndexOf(child) == -1)
            {
                childs.Add(child);
                child.parent = this;
                OnAttachChild(child);
                return true;
            }

            return false;
        }

        protected virtual void OnAttachChild(Object child)
        {
            
        }

        public void DetachChild(Object child)
        {
            if (DetachChild_Internal(child))
            {
                child.OnSetParent();
            }
        }
        
        private bool DetachChild_Internal(Object child)
        {
            if (childs.Remove(child))
            {
                child.parent = null;
                OnDetachChild(child);
            }
            
            return false;
        }

        protected virtual void OnDetachChild(Object child)
        {
            
        }

        #endregion

        private void Dispose()
        {
            destroyed = true;
            while (childCount > 0)
            {
                var child = childs[childCount - 1];
                Destroy(child);
            }
            
            childs.Clear();
            if (parent != null)
            {
                if (parent.destroyed)
                {
                    parent.childs.Remove(this);
                    parent = null;
                }
                else
                {
                    parent.DetachChild_Internal(this);
                }
            }
        }

#if UNITY_EDITOR
        public override string ToString()
        {
            return name;
        }
#endif
    }
    
    public partial class Object
    {
        private static int uIndex;
        private static int uEnd;
        internal static readonly List<Object> objects = new List<Object>();

        private static bool inDispose;

        public static void Init()
        {
            objects.Clear();
            inDispose = false;
        }

        public static T Create<T>() where T : Object, new()
        {
            var obj = new T();
            objects.Add(obj);
            obj.OnAwake();
            return obj;
        }

        public static T Create<T>(Object parent) where T : Object, new()
        {
            var obj = new T();
            objects.Add(obj);
            obj.SetParent_Internal(parent);
            obj.OnAwake();
            return obj;
        }
        
        public static Object Create(Type type)
        {
            if (!(Activator.CreateInstance(type) is Object obj))
            {
                return null;
            }
            
            objects.Add(obj);
            obj.OnAwake();
            return obj;
        }

        public static Object Create(Type type, Object parent)
        {
            if (!(Activator.CreateInstance(type) is Object obj))
            {
                return null;
            }

            objects.Add(obj);
            obj.SetParent_Internal(parent);
            obj.OnAwake();
            return obj;
        }

        public static void Destroy(Object obj)
        {
            if (obj == null || obj.destroyed)
            {
                return;
            }
            
            obj.OnDestroy();
            obj.Dispose();

            if (inDispose)
            {
                return;
            }

            var index = objects.IndexOf(obj);
            if (index < 0)
            {
                return;
            }

            objects.RemoveAt(index);

            uEnd -= 1;
            uIndex -= index > uIndex ? 0 : 1;
        }

        public static void Update()
        {
            for (uIndex = 0, uEnd = objects.Count; uIndex < uEnd; uIndex++)
            {
                objects[uIndex].OnUpdate();
            }
        }

        public static void Clear()
        {
            inDispose = true;
            
            foreach (var obj in objects)
            {
                Destroy(obj);
            }
            
            objects.Clear();
            inDispose = false;
        }
    }
}