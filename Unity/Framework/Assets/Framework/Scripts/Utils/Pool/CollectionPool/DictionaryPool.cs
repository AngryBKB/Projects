using System;
using System.Collections.Generic;

namespace Framework.Pool
{
    public static class DictionaryPool
    {
        private static readonly Dictionary<Type, IObjectPool> pools = new Dictionary<Type, IObjectPool>();

        public static Dictionary<TKey, TValue> Get<TKey, TValue>()
        {
            var pool = GetPool<TKey, TValue>(true);
            return pool.Get();
        }

        public static PooledObject<Dictionary<TKey, TValue>> Get<TKey, TValue>(out Dictionary<TKey, TValue> collection)
        {
            var pool = GetPool<TKey, TValue>(true);
            return pool.Get(out collection);
        }
        
        public static void Release<TKey, TValue>(Dictionary<TKey, TValue> collection)
        {
            if (collection == null)
            {
                return;
            }

            var pool = GetPool<TKey, TValue>(true);
            if (pool != null)
            {
                pool.Release(collection);
            }
        }

        public static void Precache<TKey, TValue>(int count)
        {
            var pool = GetPool<TKey, TValue>(true);
            if (pool != null)
            {
                pool.Precache(count);
            }
        }

        public static void Remove<TKey, TValue>(int count)
        {
            var pool = GetPool<TKey, TValue>();
            if (pool != null)
            {
                pool.Remove(count);
            }
        }

        private static ObjectPool<Dictionary<TKey, TValue>> GetPool<TKey, TValue>(bool createIfNotExist = false)
        {
            var type = typeof(Dictionary<TKey, TValue>);
            if (!pools.TryGetValue(type, out var collectionPool))
            {
                if (createIfNotExist)
                {
                    collectionPool = new ObjectPool<Dictionary<TKey, TValue>>(() => new Dictionary<TKey, TValue>(1024), releaseFunc: collection => collection.Clear());
                    pools[type] = collectionPool;
                }
            }

            return (ObjectPool<Dictionary<TKey, TValue>>)collectionPool;
        }

        public static void Clear<TKey, TValue>()
        {
            var pool = GetPool<TKey, TValue>();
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