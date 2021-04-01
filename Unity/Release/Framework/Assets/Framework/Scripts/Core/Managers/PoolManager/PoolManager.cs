using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.Core
{
    public sealed class PoolManager : Manager<PoolManager>
    {
        private GameObject gameObject;
        private readonly CachePool cachePool = new CachePool();
        private readonly Dictionary<string, ObjectPool> objectPools = new Dictionary<string, ObjectPool>();
        private readonly Dictionary<string, ClassPool> classPools = new Dictionary<string, ClassPool>();

        private PoolManager()
        {
        }

        public override void Awake()
        {
            gameObject = new GameObject("Pools");
            gameObject.transform.SetParent(Game.Instance.transform);
        }


        #region Cache Pool

        public void CacheToPool(string key, object value)
        {
            if (string.IsNullOrEmpty(key) || value == null)
            {
                throw new ArgumentNullException();
            }

            cachePool.Cache(key, value);
        }

        public T GetFromCache<T>(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                throw new ArgumentNullException();
            }

            return (T) cachePool.Get(key);
        }

        public void ReleaseCache(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                throw new ArgumentNullException();
            }

            cachePool.Release(key);
        }

        public void ReleaseAllCache()
        {
            cachePool.ReleaseAll();
        }

        #endregion


        #region Reusable Object
        public T GetObject<T>(string name, Transform parent = null, params object[] args) where T : ReusableObject
        {
            var objectPool = RequireObjectPool(name, false);
            var reusable = objectPool.Get(parent, args);
            return (T) reusable;
        }
        
        public GameObject GetObject(string name, Transform parent = null, params object[] args)
        {
            var objectPool = RequireObjectPool(name, false);
            var reusable = objectPool.Get(parent, args);
            return  reusable.gameObject;
        }

        public async UniTask<T> GetObjectAsync<T>(string name, Transform parent = null, params object[] args) where T : ReusableObject
        {
            var objectPool = RequireObjectPool(name);
            await objectPool;
            var reusable = objectPool.Get(parent, args);
            return (T) reusable;
        }

        public async UniTask<GameObject> GetObjectAsync(string name, Transform parent = null, params object[] args)
        {
            var reusable = await GetObjectAsync<ReusableObject>(name, parent, args);
            return reusable.gameObject;
        }

        public void ReleaseObject(ReusableObject reusable)
        {
            if (reusable == null)
            {
                return;
            }

            string name = reusable.pool.name;
            if (!objectPools.ContainsKey(name))
            {
                Log.Warning($"[Pool Manager:ReleaseObject] {name} not belonging to any object pool!");
                return;
            }

            objectPools[name].Release(reusable);
        }

        public void ReleaseAllObject(string name)
        {
            if (!objectPools.ContainsKey(name))
            {
                Log.Warning($"[Pool Manager:ReleaseAllObject] not exist object pool for {name}");
                return;
            }

            objectPools[name].ReleaseAll();
        }

        private ObjectPool RequireObjectPool(string name, bool async = true)
        {
            if (!objectPools.TryGetValue(name, out var objectPool))
            {
                var asset = Assets.LoadAsset(name, async);
                var parent = new GameObject($"{name}s").transform;
                parent.SetParent(gameObject.transform);
                objectPool = new ObjectPool(asset, name, parent);
                objectPools.Add(name, objectPool);
            }

            return objectPool;
        }

        public void ReleaseAllObject()
        {
            foreach (var objectPool in objectPools.Values)
            {
                objectPool.ReleaseAll();
            }
        }

        public void ClearObjectPool(string name)
        {
            if (!objectPools.ContainsKey(name))
            {
                Log.Warning($"[Pool Manager:ClearObjectPool] not exist object pool for {name}");
                return;
            }

            objectPools[name].ClearPool();
            objectPools.Remove(name);
        }

        public void ClearObjectPool()
        {
            foreach (var objectPool in objectPools.Values)
            {
                objectPool.ClearPool();
            }

            objectPools.Clear();
        }

        #endregion


        #region Reusable Class

        public T GetClass<T>(params object[] args) where T : ReusableClass
        {
            string name = typeof(T).FullName;
            if (string.IsNullOrEmpty(name))
            {
                return null;
            }

            var classPool = RequireClassPool(name, typeof(T));
            return (T) classPool.Get(args);
        }

        private ClassPool RequireClassPool(string name, Type type)
        {
            if (!classPools.TryGetValue(name, out var classPool))
            {
                classPool = new ClassPool(name, type);
                classPools.Add(name, classPool);
            }

            return classPool;
        }

        public void ReleaseClass(ReusableClass reusable)
        {
            if (reusable == null)
            {
                return;
            }

            string name = reusable.pool.name;
            if (!classPools.ContainsKey(name))
            {
                Log.Warning($"[Pool Manager:ReleaseClass] {name} not belonging to any class pool!");
                return;
            }

            classPools[name].Release(reusable);
        }

        public void ReleaseAllClass<T>() where T : ReusableClass
        {
            string name = typeof(T).FullName;
            if (string.IsNullOrEmpty(name))
            {
                return;
            }

            if (!classPools.ContainsKey(name))
            {
                Log.Warning($"[Pool Manager:ReleaseAllClass] not exist class pool for {name}");
                return;
            }

            classPools[name].ReleaseAll();
        }

        public void ReleaseAllClass()
        {
            foreach (var classPool in classPools.Values)
            {
                classPool.ReleaseAll();
            }
        }

        public void ClearClassPool<T>() where T : ReusableClass
        {
            string name = typeof(T).FullName;
            if (string.IsNullOrEmpty(name))
            {
                return;
            }

            if (!classPools.ContainsKey(name))
            {
                Log.Warning($"[Pool Manager:ClearClassPool] not exist class pool for {name}");
                return;
            }

            classPools[name].ClearPool();
            classPools.Remove(name);
        }

        public void ClearClassPool()
        {
            foreach (var classPool in classPools.Values)
            {
                classPool.ClearPool();
            }

            classPools.Clear();
        }

        #endregion


        public override void Dispose()
        {
            cachePool.Clear();
            ClearObjectPool();
            ClearClassPool();
            Object.Destroy(gameObject);
            gameObject = null;
            base.Dispose();
        }

#if UNITY_EDITOR
        public override string ToString()
        {
            var builder = new System.Text.StringBuilder();
            builder.AppendLine($"[Pool Manager]----------------------------------------------");
            builder.AppendLine($"ObjectPool({objectPools.Count}):");
            foreach (var pool in objectPools.Values)
            {
                builder.AppendLine($"{pool}");
            }

            builder.AppendLine($"\nClassPool({classPools.Count}):");
            foreach (var pool in classPools.Values)
            {
                builder.AppendLine($"{pool}");
            }

            builder.AppendLine($"\nCachePool({cachePool.count}):");
            builder.AppendLine($"{cachePool}");

            return builder.ToString().TrimEnd('\n', '\r');
        }
#endif
    }
}