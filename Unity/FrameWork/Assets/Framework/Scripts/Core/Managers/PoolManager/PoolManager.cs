using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.Core {
    public sealed class PoolManager : Manager<PoolManager> {
        private GameObject gameObject;
        private readonly CachePool cachePool = new CachePool();
        private readonly Dictionary<string, ObjectPool> objectPools = new Dictionary<string, ObjectPool>();
        private readonly Dictionary<string, ClassPool> classPools = new Dictionary<string, ClassPool>();

        private PoolManager() {
        
        }

#if UNITY_EDITOR
        private Coroutine coroutineContent;
        private System.Collections.IEnumerator UpdateContent() {
            while (true) {
                System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder();
                stringBuilder.Append("[Pool Manager:ObjectPool] total: " + objectPools.Count + "\n");
                foreach (var pool in objectPools.Values) {
                    stringBuilder.Append(pool);
                }

                stringBuilder.Append("-------------------------------------------------\n");
                stringBuilder.Append("[Pool Manager:ClassPool] total: " + classPools.Count + "\n");
                foreach (var pool in classPools.Values) {
                    stringBuilder.Append(pool);
                }
            
                stringBuilder.Append("-------------------------------------------------\n");
                stringBuilder.Append("[Pool Manager:CachePool] total: " + cachePool.count + "\n");
                stringBuilder.Append(cachePool);

                GameManager.Instance.poolManagerContent = stringBuilder.ToString().TrimEnd('\n');
                yield return null;
            }
        }
#endif

        public override void Init() {
            gameObject = new GameObject("Pools");
            gameObject.transform.SetParent(GameManager.Instance.transform);
        
#if UNITY_EDITOR
            coroutineContent = GameManager.Instance.AddCoroutine(UpdateContent());
#endif
        }
    

        #region Cache Pool

        public void CacheToPool(string key, object value) {
            if (string.IsNullOrEmpty(key) || value == null) {
                throw new ArgumentNullException();
            }
        
            cachePool.Cache(key, value);
        }

        public T GetFromCache<T>(string key) {
            if (string.IsNullOrEmpty(key)) {
                throw new ArgumentNullException();
            }

            return (T) cachePool.Get(key);
        }

        public void ReleaseCache(string key) {
            if (string.IsNullOrEmpty(key)) {
                throw new ArgumentNullException();
            }

            cachePool.Release(key);
        }

        public void ReleaseAllCache() {
            cachePool.ReleaseAll();
        }

        #endregion
    

        #region Reusable Object
    
        public T GetObject<T>(string name, params object[] args) where T : ReusableObject {
            if (!objectPools.TryGetValue(name, out var objectPool)) {
                objectPool = CreateObjectPool(name);
                objectPools.Add(name, objectPool);
            }

            return (T) objectPool.Get(args);
        }
    
        public GameObject GetObject(string name, params object[] args) {
            return GetObject<ReusableObject>(name, args).gameObject;
        }

        public void ReleaseObject(ReusableObject reusable) {
            if (reusable == null) {
                throw new ArgumentNullException();
            }
        
            string name = reusable.pool.name;
            if (!objectPools.ContainsKey(name)) {
                Log.Warning("[Pool Manager:ReleaseObject] " + name + " not belonging to any object pool!");
                return;
            }
        
            objectPools[name].Release(reusable);
        }

        public void ReleaseAllObject(string name) {
            if (!objectPools.ContainsKey(name)) {
                Log.Warning($"[Pool Manager:ReleaseAllObject] not exist object pool for {name}");
                return;
            }
        
            objectPools[name].ReleaseAll();
        }

        private ObjectPool CreateObjectPool(string name) {
            GameObject prefab = ResourcesManager.LoadAsset<GameObject>(name);
            Transform parent = new GameObject(name + "s").transform;
            parent.SetParent(gameObject.transform);

            return new ObjectPool(prefab, name, parent);
        }
    
        public void ReleaseAllObject() {
            foreach (var objectPool in objectPools.Values) {
                objectPool.ReleaseAll();
            }
        }

        public void ClearObjectPool(string name) {
            if (!objectPools.ContainsKey(name)) {
                Log.Warning($"[Pool Manager:ClearObjectPool] not exist object pool for {name}");
                return;
            }
        
            objectPools[name].ClearPool();
            objectPools.Remove(name);
        }

        public void ClearObjectPool() {
            foreach (var objectPool in objectPools.Values) {
                objectPool.ClearPool();
            }
        
            objectPools.Clear();
        }
    
        #endregion
    

        #region Reusable Class
    
        public T GetClass<T>(params object[] args) where T : ReusableClass {
            string name = typeof(T).FullName;
            if (string.IsNullOrEmpty(name)) {
                return null;
            }
        
            if (!classPools.TryGetValue(name, out var classPool)) {
                classPool = new ClassPool(name, typeof(T));
                classPools.Add(name, classPool);
            }

            return (T) classPool.Get(args);
        }

        public void ReleaseClass(ReusableClass reusable) {
            if (reusable == null) {
                throw new ArgumentNullException();
            }

            string name = reusable.pool.name;
            if (!classPools.ContainsKey(name)) {
                Log.Warning("[Pool Manager:ReleaseClass] " + name + " not belonging to any class pool!");
                return;
            }

            classPools[name].Release(reusable);
        }

        public void ReleaseAllClass<T>() where T : ReusableClass {
            string name = typeof(T).FullName;
            if (string.IsNullOrEmpty(name)) {
                return;
            }
        
            if (!classPools.ContainsKey(name)) {
                Log.Warning($"[Pool Manager:ReleaseAllClass] not exist class pool for {name}");
                return;
            }
        
            classPools[name].ReleaseAll();
        }

        public void ReleaseAllClass() {
            foreach (var classPool in classPools.Values) {
                classPool.ReleaseAll();
            }
        }

        public void ClearClassPool<T>() where T : ReusableClass {
            string name = typeof(T).FullName;
            if (string.IsNullOrEmpty(name)) {
                return;
            }
        
            if (!classPools.ContainsKey(name)) {
                Log.Warning($"[Pool Manager:ClearClassPool] not exist class pool for {name}");
                return;
            }
        
            classPools[name].ClearPool();
            classPools.Remove(name);
        }

        public void ClearClassPool() {
            foreach (var classPool in classPools.Values) {
                classPool.ClearPool();
            }
        
            classPools.Clear();
        }
    
        #endregion
    

        public override void Dispose() {
#if UNITY_EDITOR
            GameManager.Instance.RemoveCoroutine(coroutineContent);
            coroutineContent = null;
#endif
            cachePool.Clear();
            ClearObjectPool();
            ClearClassPool();
            Object.Destroy(gameObject);
            gameObject = null;
        
            base.Dispose();
        }
    }
}