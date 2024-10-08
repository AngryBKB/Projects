using System;

namespace Framework.Pool
{
    public struct PooledObject<T> : IDisposable where T : class
    {
        private readonly T t;
        private readonly IObjectPool<T> pool;

        public PooledObject(T t, IObjectPool<T> pool)
        {
            this.t = t;
            this.pool = pool;
        }
        
        public void Dispose()
        {
            pool.Release(t);
        }
    }
}