using System;
using System.Collections.Generic;

namespace Framework.Pool
{
    public static class DictionaryPool
    {
        private static readonly Dictionary<KeyValueType, ICollectionPool> collectionPools = new Dictionary<KeyValueType, ICollectionPool>(KeyValueType.comparer);

        public static Dictionary<TKey, TValue> Get<TKey, TValue>()
        {
            var collectionPool = GetCollection<TKey, TValue>(true);
            return collectionPool.Get();
        }

        public static PooledObject<Dictionary<TKey, TValue>> Get<TKey, TValue>(out Dictionary<TKey, TValue> collection)
        {
            var collectionPool = GetCollection<TKey, TValue>(true);
            return collectionPool.Get(out collection);
        }
        
        public static void Release<TKey, TValue>(Dictionary<TKey, TValue> collection)
        {
            if (collection == null)
            {
                return;
            }

            var collectionPool = GetCollection<TKey, TValue>(true);
            if (collectionPool != null)
            {
                collectionPool.Release(collection);
            }
        }

        public static void Precache<TKey, TValue>(int count)
        {
            var collectionPool = GetCollection<TKey, TValue>(true);
            if (collectionPool != null)
            {
                collectionPool.Precache(count);
            }
        }

        public static void Remove<TKey, TValue>(int count)
        {
            var collectionPool = GetCollection<TKey, TValue>();
            if (collectionPool != null)
            {
                collectionPool.Remove(count);
            }
        }

        private static CollectionPool<Dictionary<TKey, TValue>, KeyValuePair<TKey, TValue>> GetCollection<TKey, TValue>(bool createIfNotExist = false)
        {
            var keyValueType = new KeyValueType(typeof(TKey), typeof(TValue));
            if (!collectionPools.TryGetValue(keyValueType, out var collectionPool))
            {
                if (createIfNotExist)
                {
                    collectionPool = new CollectionPool<Dictionary<TKey, TValue>, KeyValuePair<TKey, TValue>>();
                    collectionPools[keyValueType] = collectionPool;
                }
            }

            return (CollectionPool<Dictionary<TKey, TValue>, KeyValuePair<TKey, TValue>>)collectionPool;
        }

        public static void Clear<TKey, TValue>()
        {
            var collectionPool = GetCollection<TKey, TValue>();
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

        private readonly struct KeyValueType : IEquatable<KeyValueType>
        {
            private readonly Type keyType;
            private readonly Type valueType;
            
            public KeyValueType(Type keyType, Type valueType)
            {
                this.keyType = keyType;
                this.valueType = valueType;
            }
            
            public bool Equals(KeyValueType other)
            {
                return keyType == other.keyType && valueType == other.valueType;
            }

            public override bool Equals(object obj)
            {
                return obj is KeyValueType other && Equals(other);
            }

            public static bool operator ==(KeyValueType left, KeyValueType right)
            {
                return left.keyType == right.keyType && left.valueType == right.valueType;
            }

            public static bool operator !=(KeyValueType left, KeyValueType right)
            {
                return !(left == right);
            }
            
            public override int GetHashCode()
            {
                return HashCode.Combine(keyType, valueType);
            }
            
            public static readonly Comparer comparer = new Comparer();
            public class Comparer : IEqualityComparer<KeyValueType>
            {
                public bool Equals(KeyValueType x, KeyValueType y)
                {
                    return x.Equals(y);
                }

                public int GetHashCode(KeyValueType obj)
                {
                    return obj.GetHashCode();
                }
            }
        }
    }
}