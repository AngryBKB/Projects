namespace Framework.Pool
{
    public static class CachePool
    {
        private static readonly CacheObject cacheObject = new CacheObject();

        public static object Get(string name)
        {
            return cacheObject.Get(name);
        }

        public static T Get<T>(string name)
        {
            return cacheObject.Get<T>(name);
        }

        public static void Cache(string name, object obj)
        {
            cacheObject.Cache(name, obj);
        }
        
        public static void Clear(string key)
        {
            cacheObject.Clear(key);
        }

        public static void Clear()
        {
            cacheObject.Clear();
        }
    }
}