namespace Framework.Pool
{
    public interface IObjectPool<T>
    {
        T Get();
        PooledObject<T> Get(out T t);
        void Release(T t);
    }
}