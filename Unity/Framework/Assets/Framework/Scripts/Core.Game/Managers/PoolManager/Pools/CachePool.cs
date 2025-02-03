using System.Collections.Generic;
using Framework.Logger;

namespace Framework.Core.Game
{
    public sealed class CachePool : IPool
    {
        public string name
        {
            get { return "CachePool"; }
        }

        public int count
        {
            get { return caches.Count; }
        }

        private readonly Dictionary<string, object> caches = new Dictionary<string, object>();

        public void Cache(string key, object value)
        {
            if (caches.ContainsKey(key))
            {
                Log.WarningFormat("cache pool already exist same key({0}), new value({1}) will replace it", key, value);
            }

            caches[key] = value;
        }

        public object Get(string key)
        {
            return caches.TryGetValue(key, out var value) ? value : default;
        }

        public void Release(string key)
        {
            caches.Remove(key);
        }

        public void ReleaseAll()
        {
            caches.Clear();
        }

        public void Clear()
        {
            caches.Clear();
        }

#if UNITY_EDITOR
        public void ToString(System.Text.StringBuilder builder)
        {
            foreach (var cache in caches)
            {
                builder.AppendFormat("{0}  {1}\n", cache.Key, cache.Value);
            }
        }
#endif
    }
}