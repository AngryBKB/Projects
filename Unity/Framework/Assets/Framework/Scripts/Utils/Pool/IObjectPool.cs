namespace Framework.Pool
{
    public interface IObjectPool
    {
        void Clear();
    }

    public interface IObjectPool<T> : IObjectPool
    {
        T Get();
        PooledObject<T> Get(out T t);
        void Release(T t);
    }
}