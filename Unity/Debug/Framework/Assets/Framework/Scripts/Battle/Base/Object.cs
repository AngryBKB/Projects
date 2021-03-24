using System;
using System.Collections.Generic;

namespace Framework.Battle
{
    public partial class Object
    {
        public bool disposed { get; private set; }

        protected virtual void OnAwake()
        {
            
        }

        protected virtual void OnUpdate()
        {
            
        }

        protected virtual void OnDestroy()
        {
            
        }

        private void Dispose()
        {
            disposed = true;
        }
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

        // public static T Create<T>(Entity parent) where T : Component, new()
        // {
        //     var component = new T {parent = parent};
        //     objects.Add(component);
        //     component.OnAwake();
        //     return component;
        // }
        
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

        public static void Destroy(Object obj)
        {
            if (obj == null || obj.disposed)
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
            if (index > uIndex)
            {
                return;
            }
            
            --uIndex;
            --uEnd;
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