using System;
using System.Collections.Generic;

namespace Framework.Pool
{
    public static class ListPool
    {
        private static readonly Dictionary<Type, IObjectPool> pools = new Dictionary<Type, IObjectPool>();

        public static List<T> Get<T>()
        {
            var pool = GetPool<T>(true);
            return pool.Get();
        }
        
        public static PooledObject<List<T>> Get<T>(out List<T> collection)
        {
            var pool = GetPool<T>(true);
            return pool.Get(out collection);
        }
        
        public static void Release<T>(List<T> collection)
        {
            if (collection == null)
            {
                return;
            }
            
            var pool = GetPool<T>(true);
            if (pool != null)
            {
                pool.Release(collection);
            }
        }
        
        public static void Precache<T>(int count)
        {
            var pool = GetPool<T>(true);
            if (pool != null)
            {
                pool.Precache(count);
            }
        }
        
        public static void Remove<T>(int count)
        {
            var pool = GetPool<T>();
            if (pool != null)
            {
                pool.Remove(count);
            }
        }
        
        private static ObjectPool<List<T>> GetPool<T>(bool createIfNotExist = false)
        {
            var type = typeof(List<T>);
            if (!pools.TryGetValue(type, out var pool))
            {
                if (createIfNotExist)
                {
                    pool = new ObjectPool<List<T>>(() => new List<T>(1024), releaseFunc: collection => collection.Clear());
                    pools[type] = pool;
                }
            }

            return (ObjectPool<List<T>>)pool;
        }

        public static void Clear<T>()
        {
            var pool = GetPool<T>();
            if (pool != null)
            {
                pool.Clear();
            }
        }
        
        public static void Clear()
        {
            foreach (var pool in pools.Values)
            {
                pool.Clear();
            }
            
            pools.Clear();
        }
    }
}