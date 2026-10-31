using System.Collections.Generic;

namespace Framework.Pool
{
    public class CollectionPool<TCollection, T> where TCollection : class, ICollection<T>, new()
    {
        private static readonly ObjectPool<TCollection> pool = new ObjectPool<TCollection>(() => new TCollection(), onRelease: collection => collection.Clear());

        protected CollectionPool()
        {
            
        }
        
        public static TCollection Get()
        {
            return pool.Get();
        }

        public static PooledObject<TCollection> Get(out TCollection collection)
        {
            return pool.Get(out collection);
        }

        public static void Release(TCollection collection)
        {
            pool.Release(collection);
        }
        
        public static void Precache(IEnumerable<TCollection> collections)
        {
            foreach (var collection in collections)
            {
                Release(collection);
            }
        }
        
        public static void Precache(int count)
        {
            pool.Precache(count);
        }

        public static void Clear()
        {
            pool.Clear();
        }
    }
}