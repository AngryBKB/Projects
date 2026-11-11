using System;
using System.Collections.Generic;

namespace Framework.Pool
{
    public static class ListPool
    {
        private static readonly Dictionary<Type, ICollectionPool> collectionPools = new Dictionary<Type, ICollectionPool>();

        public static List<T> Get<T>()
        {
            var collectionPool = GetCollection<T>(true);
            return collectionPool.Get();
        }
        
        public static PooledObject<List<T>> Get<T>(out List<T> collection)
        {
            var collectionPool = GetCollection<T>(true);
            return collectionPool.Get(out collection);
        }
        
        public static void Release<T>(List<T> collection)
        {
            if (collection == null)
            {
                return;
            }
            
            var collectionPool = GetCollection<T>(true);
            if (collectionPool != null)
            {
                collectionPool.Release(collection);
            }
        }
        
        public static void Precache<T>(int count)
        {
            var collectionPool = GetCollection<T>(true);
            if (collectionPool != null)
            {
                collectionPool.Precache(count);
            }
        }
        
        public static void Remove<T>(int count)
        {
            var collectionPool = GetCollection<T>();
            if (collectionPool != null)
            {
                collectionPool.Remove(count);
            }
        }
        
        private static CollectionPool<List<T>, T> GetCollection<T>(bool createIfNotExist = false)
        {
            var type = typeof(T);
            if (!collectionPools.TryGetValue(type, out var collectionPool))
            {
                if (createIfNotExist)
                {
                    collectionPool = new CollectionPool<List<T>, T>();
                    collectionPools[type] = collectionPool;
                }
            }

            return (CollectionPool<List<T>, T>)collectionPool;
        }

        public static void Clear<T>()
        {
            var collectionPool = GetCollection<T>();
            if (collectionPool != null)
            {
                collectionPool.Clear();
            }
        }
        
        public static void Clear()
        {
            foreach (var collectionPool in collectionPools.Values)
            {
                collectionPool.Clear();
            }
        }
    }
}