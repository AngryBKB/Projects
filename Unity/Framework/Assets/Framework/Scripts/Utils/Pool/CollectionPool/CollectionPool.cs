using System.Collections.Generic;

namespace Framework.Pool
{
    public class CollectionPool<TCollection, T> : ICollectionPool where TCollection : class, ICollection<T>, new()
    {
        private readonly ObjectPool<TCollection> pool = new ObjectPool<TCollection>(() => new TCollection(), releaseFunc: collection => collection.Clear());

        public TCollection Get()
        {
            return pool.Get();
        }

        public PooledObject<TCollection> Get(out TCollection collection)
        {
            return pool.Get(out collection);
        }

        public void Release(TCollection collection)
        {
            pool.Release(collection);
        }
        
        public void Precache(int count)
        {
            pool.Precache(count);
        }
        
        public void Remove(int count)
        {
            pool.Remove(count);
        }

        public void Clear()
        {
            pool.Clear();
        }
    }
}