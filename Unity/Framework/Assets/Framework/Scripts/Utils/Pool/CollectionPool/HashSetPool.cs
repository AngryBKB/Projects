using System;
using System.Collections.Generic;

namespace Framework.Pool
{
    public static class HashSetPool
    {
        private static readonly Dictionary<Type, IObjectPool> pools = new Dictionary<Type, IObjectPool>();

        public static HashSet<T> Get<T>()
        {
            var pool = GetPool<T>(true);
            return pool.Get();
        }
        
        public static PooledObject<HashSet<T>> Get<T>(out HashSet<T> collection)
        {
            var pool = GetPool<T>(true);
            return pool.Get(out collection);
        }
        
        public static void Release<T>(HashSet<T> collection)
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
        
        private static ObjectPool<HashSet<T>> GetPool<T>(bool createIfNotExist = false)
        {
            var type = typeof(HashSet<T>);
            if (!pools.TryGetValue(type, out var pool))
            {
                if (createIfNotExist)
                {
                    pool = new ObjectPool<HashSet<T>>(() => new HashSet<T>(1024), releaseFunc: collection => collection.Clear());
                    pools[type] = pool;
                }
            }

            return (ObjectPool<HashSet<T>>)pool;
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