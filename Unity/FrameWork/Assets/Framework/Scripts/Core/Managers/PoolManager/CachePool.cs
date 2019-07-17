using System.Collections.Generic;
using UnityEngine;

public class CachePool {
    private readonly Dictionary<string, object> caches = new Dictionary<string, object>();

    public void Cache(string name, object value) {
        if (caches.ContainsKey(name)) {
            Debug.LogWarning($"cache pool already exist same key({name}), new value({value}) will replace it");
        }

        caches[name] = value;
    }

    public T Get<T>(string name) {
        return caches.TryGetValue(name, out var value) ? (T) value : default;
    }

    public void Release(string name) {
        caches.Remove(name);
    }

    public void ReleaseAll() {
        caches.Clear();
    }
}