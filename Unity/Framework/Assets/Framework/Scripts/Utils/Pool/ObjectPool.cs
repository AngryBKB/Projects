using System;
using System.Collections.Generic;

namespace Framework.Pool
{
    public class ObjectPool<T> : IObjectPool<T> where T : class
    {
        private readonly List<T> list;
        private readonly Func<T> createFunc;
        private readonly Action<T> onGet;
        private readonly Action<T> onRelease;
        private readonly Action<T> onDestroy;
        private readonly int maxSize;

        public ObjectPool(Func<T> createFunc, Action<T> onGet = null, Action<T> onRelease = null, Action<T> onDestroy = null, int capacity = 32, int maxSize = 1000)
        {
            list = new List<T>(capacity);
            this.createFunc = createFunc;
            this.onGet = onGet;
            this.onRelease = onRelease;
            this.onDestroy = onDestroy;
            this.maxSize = maxSize;
        }

        public T Get()
        {
            T t;
            var count = list.Count;
            if (count > 0)
            {
                var last = count - 1;
                t = list[last];
                list.RemoveAt(last);
            }
            else
            {
                t = createFunc();
            }

            if (onGet != null)
            {
                onGet(t);
            }
            
            return t;
        }

        public PooledObject<T> Get(out T t)
        {
            t = Get();
            var pooledObject = new PooledObject<T>(t, this);

            return pooledObject;
        }

        public void Release(T t)
        {
            if (list.Count >= maxSize)
            {
                if (onDestroy != null)
                {
                    onDestroy(t);
                }
            }
            else
            {
                if (onRelease != null)
                {
                    onRelease(t);
                }
                
                list.Add(t);
            }
        }

        public void Precache(int count)
        {
            for (var i = 0; i < count; i++)
            {
                var t = createFunc();
                list.Add(t);
            }
        }

        public void Clear()
        {
            if (onDestroy != null)
            {
                foreach (var l in list)
                {
                    onDestroy(l);
                }
            }
            
            list.Clear();
        }
    }
}