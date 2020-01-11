using System.Collections.Generic;

namespace Framework.Core {
    public sealed class CachePool : IPool {
        public string name {
            get { return "CachePool"; }
        }
    
        public int count {
            get { return caches.Count; }
        }
    
        private readonly Dictionary<string, object> caches = new Dictionary<string, object>();

        public void Cache(string key, object value) {
            if (caches.ContainsKey(key)) {
                Log.Warning($"[Cache Pool:Cache] cache pool already exist same key({key}), new value({value}) will replace it");
            }

            caches[key] = value;
        }

        public object Get(string key) {
            return caches.TryGetValue(key, out var value) ? value : default;
        }

        public void Release(string key) {
            caches.Remove(key);
        }

        public void ReleaseAll() {
            caches.Clear();
        }

        public void Clear() {
            caches.Clear();
        }
    
#if UNITY_EDITOR
        public override string ToString() {
            System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder();
            foreach (var cache in caches) {
                stringBuilder.Append(cache.Key + "  " + cache.Value + "\n");
            }

            return stringBuilder.ToString();
        }
#endif
    }
}