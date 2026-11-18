using System;
using Framework.Pool;
using UnityEngine.EventSystems;

namespace Framework.Core.Game
{
    internal sealed class CachePool : IPool
    {
        private readonly CacheObject cacheObject = new CacheObject();

        public string name
        {
            get { return "CachePool"; }
        }

        public int count
        {
            get { return cacheObject.count; }
        }

        public object Get(string key)
        {
            return cacheObject.Get(key);
        }

        public void Cache(string key, object value)
        {
            cacheObject.Cache(key, value);
        }

        public void Clear(string key)
        {
            cacheObject.Clear(key);
        }

        public void ClearAll()
        {
            cacheObject.Clear();
        }

        public void Clear()
        {
            cacheObject.Clear();
        }

#if UNITY_EDITOR
        public void ToString(System.Text.StringBuilder builder)
        {
            foreach (var cache in cacheObject.caches)
            {
                builder.AppendFormat("key:{0}", cache.Key);
                foreach (var value in cache.Value)
                {
                    builder.AppendFormat("{0} ", value);
                }

                builder.AppendFormat(Environment.NewLine);
            }
        }
#endif
    }
}