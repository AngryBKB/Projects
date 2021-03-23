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
            objects.Add(obj);
            obj.OnInit(args);
            obj.OnCreate();
            return obj;
        }
        
        public static Object Create(Type type, params object[] args)
        {
            if (!(Activator.CreateInstance(type) is Object obj))
            {
                return null;
            }
            
            objects.Add(obj);
            obj.OnInit(args);
            obj.OnCreate();
            return obj;
        }

        public static void Destroy(Object obj)
        {
            obj.OnDestroy();
            obj.Dispose();

            if (inDispose)
            {
                return;
            }
            
            objects.Remove(obj);
        }

        public static void Update()
        {
            for (int i = 0; i < objects.Count; i++)
            {
                var obj = objects[i];
                obj.OnUpdate();
                if (obj.disposed)
                {
                    --i;
                }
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