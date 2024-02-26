using System.Collections.Generic;
using Framework.Extension;

namespace Framework.Pool
{
    public static class CachePool
    {
        private static readonly Dictionary<string, List<object>> caches = new Dictionary<string, List<object>>(32);

        public static object Get(string name)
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
        
        public static T Get<T>(string name)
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

        public static void Cache(string name, object obj)
        {
            if (!caches.TryGetValue(name, out var list))
            {
                list = new List<object>(32);
                caches.Add(name, list);
            }

            list.Add(obj);
        }
    }
}