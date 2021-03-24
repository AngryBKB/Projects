using System;
using System.Collections.Generic;

namespace Framework.Battle
{
    public partial class Object : IDisposable
    {
        public bool disposed { get; private set; }

        protected virtual void OnInit(params object[] args)
        {
            
        }

        protected virtual void OnCreate()
        {
            
        }

        protected virtual void OnUpdate()
        {
            
        }

        protected virtual void OnDestroy()
        {
            
        }

        public void Dispose()
        {
            disposed = true;
        }
    }
    
    public partial class Object
    {
        private static int uIndex;
        private static int uEnd;
        private static readonly List<Object> objects = new List<Object>();

        public static bool inDispose { get; private set; }

        public static void Init()
        {
            objects.Clear();
            inDispose = false;
        }
        
        public static T Create<T>(params object[] args) where T : Object, new()
        {
            var obj = new T();
            InitObject(obj, args);
            return obj;
        }
        
        public static Object Create(Type type, params object[] args)
        {
            if (!(Activator.CreateInstance(type) is Object obj))
            {
                return null;
            }

            InitObject(obj, args);
            return obj;
        }

        private static void InitObject(Object obj, params object[] args)
        {
            objects.Add(obj);
            obj.OnInit(args);
            obj.OnCreate();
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
            if (index <= uIndex)
            {
                --uIndex;
                --uEnd;
            }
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