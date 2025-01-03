using System;
using System.Collections.Generic;
using Framework.Logger;
using UnityEngine;

namespace Framework.Core.Game
{
    public sealed class PoolManager : Manager
    {
        private readonly CachePool cachePool = new CachePool();
        private readonly Dictionary<string, ObjectPool> objectPools = new Dictionary<string, ObjectPool>();
        private readonly Dictionary<string, ClassPool> classPools = new Dictionary<string, ClassPool>();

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
        public ReusableObjectOperation GetObject(string objectName, Transform parent = null, params object[] args)
        {
            var objectPool = RequireObjectPool(objectName);
            var reusable = objectPool.Get(new ReusableObjectParam { parent = parent, args = args });
            return reusable;
        }
        
        // public GameObject GetObject(string objectName, Transform parent = null, params object[] args)
        // {
        //     var objectPool = RequireObjectPool(objectName, false);
        //     var reusable = objectPool.Get(parent, args);
        //     return  reusable.gameObject;
        // }

        public void ReleaseObject(ReusableObjectOperation op)
        {
            if (op == null)
            {
                return;
            }

            string poolName = op.pool.name;
            if (!objectPools.ContainsKey(poolName))
            {
                Log.Warning("[Pool Manager:ReleaseObject] {0} not belonging to any object pool!", poolName);
                return;
            }

            objectPools[poolName].Release(op);
        }

        public void ReleaseAllObject(string objectName)
        {
            if (!objectPools.ContainsKey(objectName))
            {
                Log.Warning("[Pool Manager:ReleaseAllObject] not exist object pool for {0}", objectName);
                return;
            }

            objectPools[objectName].ReleaseAll();
        }

        private ObjectPool RequireObjectPool(string objectName, bool async = true)
        {
            if (!objectPools.TryGetValue(objectName, out var objectPool))
            {
                Asset asset;
                if (async)
                {
                    asset = Assets.current.LoadAssetAsync<GameObject>(objectName);
                }
                else
                {
                    asset = Assets.current.LoadAsset<GameObject>(objectName);
                }
                
                var parent = new GameObject($"{objectName}s").transform;
                parent.SetParent(transform);
                objectPool = new ObjectPool(asset, objectName, parent);
                objectPools.Add(objectName, objectPool);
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

        public void ClearObjectPool(string objectName)
        {
            if (!objectPools.ContainsKey(objectName))
            {
                Log.Warning("[Pool Manager:ClearObjectPool] not exist object pool for {0}", objectName);
                return;
            }

            objectPools[objectName].ClearPool();
            objectPools.Remove(objectName);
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
            var classPool = RequireClassPool(typeof(T));
            return (T) classPool.Get(args);
        }

        private ClassPool RequireClassPool(Type type)
        {
            var typeName = type.FullName;
            if (!classPools.TryGetValue(typeName, out var classPool))
            {
                classPool = new ClassPool(typeName, type);
                classPools.Add(typeName, classPool);
            }

            return classPool;
        }

        public void ReleaseClass(ReusableClass reusable)
        {
            if (reusable == null)
            {
                return;
            }

            string poolName = reusable.pool.name;
            if (!classPools.ContainsKey(poolName))
            {
                Log.Warning("[Pool Manager:ReleaseClass] {0} not belonging to any class pool!", poolName);
                return;
            }

            classPools[poolName].Release(reusable);
        }

        public void ReleaseAllClass<T>() where T : ReusableClass
        {
            string typeName = typeof(T).FullName;
            if (string.IsNullOrEmpty(typeName))
            {
                return;
            }

            if (!classPools.ContainsKey(typeName))
            {
                Log.Warning("[Pool Manager:ReleaseAllClass] not exist class pool for {0}", typeName);
                return;
            }

            classPools[typeName].ReleaseAll();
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
            string typeName = typeof(T).FullName;
            if (string.IsNullOrEmpty(typeName))
            {
                return;
            }

            if (!classPools.ContainsKey(typeName))
            {
                Log.Warning("[Pool Manager:ClearClassPool] not exist class pool for {0}", typeName);
                return;
            }

            classPools[typeName].ClearPool();
            classPools.Remove(typeName);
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
            objectPools.Clear();
            classPools.Clear();
            base.Dispose();
        }

#if UNITY_EDITOR
        public override void ToString(System.Text.StringBuilder builder)
        {
            builder.AppendLine("Pool Manager:");
            builder.AppendFormat("ObjectPool({0}):\n", objectPools.Count);
            foreach (var pool in objectPools.Values)
            {
                pool.ToString(builder);
            }

            builder.AppendFormat("\nClassPool({0}):\n", classPools.Count);
            foreach (var pool in classPools.Values)
            {
                pool.ToString(builder);
            }

            builder.AppendFormat("\nCachePool({0}):\n", cachePool.count);
            cachePool.ToString(builder);
        }
#endif
    }
}