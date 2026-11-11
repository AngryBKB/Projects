using System;
using System.Collections.Generic;
using Framework.Logger;

namespace Framework.Pool
{
    public class ObjectPool<T> : IObjectPool<T>
    {
        private readonly Queue<T> queue;
        private readonly Func<T> createFunc;
        private readonly Action<T> getFunc;
        private readonly Action<T> releaseFunc;
        private readonly Action<T> destroyFunc;
        private readonly int maxSize;

        public int objectCount
        {
            get
            {
                return queue.Count;
            }
        }

        public int poolMaxSize
        {
            get
            {
                return maxSize;
            }
        }

        public ObjectPool(Func<T> createFunc, Action<T> getFunc = null, Action<T> releaseFunc = null, Action<T> destroyFunc = null, int capacity = 32, int maxSize = 1000)
        {
            queue = new Queue<T>(capacity);
            this.createFunc = createFunc;
            this.getFunc = getFunc;
            this.releaseFunc = releaseFunc;
            this.destroyFunc = destroyFunc;
            this.maxSize = maxSize;
        }

        public T Get()
        {
            T t;
            if (queue.Count > 0)
            {
                t = queue.Dequeue();
            }
            else
            {
                t = createFunc();
            }

            if (getFunc != null)
            {
                getFunc(t);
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
            if (releaseFunc != null)
            {
                releaseFunc(t);
            }
            
            if (queue.Count >= maxSize)
            {
                Log.WarningFormat("Object pool reached max size, releasing object instead of pooling {0}", t);

                if (destroyFunc != null)
                {
                    destroyFunc(t);
                }
            }
            else
            {
                queue.Enqueue(t);
            }
        }

        public void Precache(int count)
        {
            for (var i = 0; i < count; i++)
            {
                if (queue.Count >= maxSize)
                {
                    Log.WarningFormat("Object pool reached max size, cannot precache more objects {0}", typeof(T));
                    return;
                }
                
                var t = createFunc();
                queue.Enqueue(t);
            }
        }

        public void Remove(int count)
        {
            for (var i = 0; i < count; i++)
            {
                if (queue.Count > 0)
                {
                    var t = queue.Dequeue();
                    if (destroyFunc != null)
                    {
                        destroyFunc(t);
                    }
                }
            }
        }
        
        public void Clear()
        {
            if (destroyFunc != null)
            {
                foreach (var q in queue)
                {
                    destroyFunc(q);
                }
            }
            
            queue.Clear();
        }
    }
}