using System.Collections.Generic;
using Framework.Extension;

namespace Framework.Pool
{
    public class CacheObject
    {
        internal readonly Dictionary<string, List<object>> caches = new Dictionary<string, List<object>>(32);

        public int count
        {
            get
            {
                var c = 0;
                foreach (var cache in caches)
                {
                    c += cache.Value.Count;
                }
                
                return c;
            }
        }
        
        public object Get(string name)
        {
            if (caches.TryGetValue(name, out var list) && list.Count > 0)
            {
                var last = list.Count - 1;
                var cache = list[last];
                list.RemoveAt(last);

                return cache;
            }

            return null;
        }
        
        public T Get<T>(string name)
        {
            if (caches.TryGetValue(name, out var list) && list.Count > 0)
            {
                for (var i = list.Count - 1; i >= 0; i--)
                {
                    var cache = list[i];
                    if (cache is T t)
                    {
                        list.RemoveAtSwap(i);
                        return t;
                    }
                }
            }

            return default;
        }

        public void Cache(string name, object obj)
        {
            if (!caches.TryGetValue(name, out var list))
            {
                list = new List<object>(32);
                caches.Add(name, list);
            }

            list.Add(obj);
        }

        public void Clear(string key)
        {
            if (caches.TryGetValue(key, out var list))
            {
                list.Clear();
                caches.Remove(key);
            }
        }
        
        public void Clear()
        {
            caches.Clear();
        }
    }
}