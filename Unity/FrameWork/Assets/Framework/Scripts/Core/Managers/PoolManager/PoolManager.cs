using System;
using UnityEngine;
using System.Collections.Generic;
using JetBrains.Annotations;
using Object = UnityEngine.Object;

public class PoolManager : Manager<PoolManager> {
    private GameObject gameObject;
    private readonly Dictionary<string, ObjectPool> objectPools = new Dictionary<string, ObjectPool>();
    private readonly Dictionary<Type, ClassPool> classPools = new Dictionary<Type, ClassPool>();

    private PoolManager() {
        
    }

    public override void Init(Callback callback, params object[] args) {
        GameObject temp = null;
        if (args != null && args.Length > 0) {
            temp = args[0] as GameObject;
        }

        if (temp == null) {
            if ((temp = GameObject.Find("PoolManager")) == null) {
                temp = new GameObject("PoolManager");
            }
            
            Object.DontDestroyOnLoad(temp);
        }
        else {
            GameObject poolsGo = new GameObject("Pools");
            poolsGo.transform.SetParent(temp.transform);
            temp = poolsGo;
        }

        gameObject = temp;
        callback?.Invoke();
    }

    public T Get<T>(string name) where T : ReusableObject {
        if (!objectPools.TryGetValue(name, out var pool)) {
            pool = CreateObjectPool(name);
            objectPools.Add(name, pool);
        }

        return pool.Get() as T;
    }

    public T Get<T>() where T : ReusableClass {
        Type type = typeof(T);
        if (!classPools.TryGetValue(type, out var classPool)) {
            classPool = new ClassPool(type);
            classPools.Add(type, classPool);
        }

        return classPool.Get() as T;
    }

    public void Release(ReusableClass reusable) {
        if (reusable == null) {
            throw new ArgumentNullException();
        }
        
        if (classPools.TryGetValue(reusable.GetType(), out var classPool)) {
            classPool.Release(reusable);
        }
    }

    public GameObject Get(string name) {
        if (!objectPools.TryGetValue(name, out var objectPool)) {
            objectPool = CreateObjectPool(name);
            objectPools.Add(name, objectPool);
        }
        
        return objectPool.Get().gameObject;
    }

    private ObjectPool CreateObjectPool(string name) {
        GameObject prefab = ResourcesManager.Load<GameObject>(name);
        Transform parent = gameObject.transform.Find(name + "s");
        if (parent == null) {
            parent = new GameObject(name + "s").transform;
            parent.SetParent(gameObject.transform);
        }
        
        return new ObjectPool(prefab, name, parent);
    }

    public void Release(GameObject go) {
        if (go == null) {
            throw new ArgumentNullException();
        }
        
        Release(go.GetComponent<ReusableObject>());
    }

    public void Release(ReusableObject reusable) {
        if (reusable == null) {
            throw new ArgumentNullException();
        }
        
        string name = reusable.name;
        if (!objectPools.ContainsKey(name)) {
            throw new Exception(name + " not belonging to any pool!");
        }
        
        objectPools[name].Release(reusable);
    }

    public void ReleaseAll(GameObject go) {
        if (go == null) {
            throw new ArgumentNullException();
        }
        
        ReleaseAll(go.GetComponent<ReusableObject>());
    }

    public void ReleaseAll(ReusableObject reusable) {
        if (reusable == null) {
            throw new ArgumentNullException();
        }

        string name = reusable.name;
        if (!objectPools.ContainsKey(name)) {
            throw new Exception(name + " not belonging to any pool!");
        }
        
        objectPools[name].ReleaseAll();
    }

    public void ReleaseAll(ReusableClass reusable) {
        if (reusable == null) {
            throw new ArgumentNullException();
        }

        ReleaseAll(reusable.GetType());
    }

    public void ReleaseAll<T>() where T : ReusableClass {
        ReleaseAll(typeof(T));
    }

    private void ReleaseAll(Type type) {
        if (!classPools.ContainsKey(type)) {
            throw new Exception(type + " not belonging to any pool!");
        }

        classPools[type].ReleaseAll();
    }

    public void ReleaseAllObject() {
        foreach (var objectPool in objectPools.Values) {
            objectPool.ReleaseAll();
        }
    }

    public void ReleaseAllClass() {
        foreach (var classPool in classPools.Values) {
            classPool.ReleaseAll();
        }
    }

    public override void Dispose() {
        objectPools.Clear();
        classPools.Clear();
        gameObject = null;
        
        base.Dispose();
    }
}