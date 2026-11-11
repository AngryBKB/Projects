using System;

namespace Framework.Pool
{
    public struct PooledObject<T> : IDisposable
    {
        private readonly T t;
        private readonly IObjectPool<T> pool;
        private bool released;

        public PooledObject(T t, IObjectPool<T> pool)
        {
            this.t = t;
            this.pool = pool;
            released = false;
        }
        
        public void Dispose()
        {
            if (!released)
            {
                pool.Release(t);
                released = true;
            }
        }
    }
}