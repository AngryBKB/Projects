namespace Framework.Pool
{
    public interface IObjectPool<T> where T : class
    {
        public T Get();
        public PooledObject<T> Get(out T t);
        public void Release(T t);
    }
}