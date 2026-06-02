namespace Framework.Pool
{
    public interface IObjectPool<T> where T : class
    {
        T Get();
        PooledObject<T> Get(out T t);
        void Release(T t);
    }
}