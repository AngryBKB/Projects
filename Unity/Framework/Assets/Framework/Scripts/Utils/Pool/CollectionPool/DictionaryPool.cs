using System;
using System.Collections.Generic;

namespace Framework.Pool
{
    public static class DictionaryPool
    {
        private static readonly Dictionary<KeyValueType, IObjectPool> pools = new Dictionary<KeyValueType, IObjectPool>(KeyValueType.comparer);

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
            var keyValueType = new KeyValueType(typeof(TKey), typeof(TValue));
            if (!pools.TryGetValue(keyValueType, out var collectionPool))
            {
                if (createIfNotExist)
                {
                    collectionPool = new ObjectPool<Dictionary<TKey, TValue>>(() => new Dictionary<TKey, TValue>(1024), releaseFunc: collection => collection.Clear());
                    pools[keyValueType] = collectionPool;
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