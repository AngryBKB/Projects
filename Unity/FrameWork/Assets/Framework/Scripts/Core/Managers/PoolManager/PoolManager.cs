using System;
using UnityEngine;
using System.Collections.Generic;
using Object = UnityEngine.Object;

public class PoolManager : Manager<PoolManager> {
    private GameObject gameObject;
    private readonly Dictionary<string, ObjectPool> pools = new Dictionary<string, ObjectPool>();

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

    public T Spawn<T>(string name) where T : ReusableObject {
        if (!pools.TryGetValue(name, out var pool)) {
            pool = CreatePool(name);
            pools.Add(name, pool);
        }

        return pool.Spawn() as T;
    }

    public GameObject Spawn(string name) {
        if (!pools.TryGetValue(name, out var pool)) {
            pool = CreatePool(name);
            pools.Add(name, pool);
        }
        
        return pool.Spawn().gameObject;
    }

    private ObjectPool CreatePool(string name) {
        GameObject prefab = ResourcesManager.Load<GameObject>(name);
        Transform parent = gameObject.transform.Find(name + "s");
        if (parent == null) {
            parent = new GameObject(name + "s").transform;
            parent.SetParent(gameObject.transform);
        }
        
        return new ObjectPool(prefab, name, parent);
    }

    public void Unspawn(GameObject go) {
        if (go == null) {
            throw new ArgumentNullException();
        }
        
        Unspawn(go.GetComponent<ReusableObject>());
    }

    public void Unspawn(ReusableObject reusable) {
        if (reusable == null) {
            throw new ArgumentNullException();
        }

        string name = reusable.name;
        if (!pools.ContainsKey(name)) {
            throw new Exception(name + " not belonging to any pool!");
        }
        
        pools[name].Unspawn(reusable);
    }

    public void UnspawnAll(GameObject go) {
        if (go == null) {
            throw new ArgumentNullException();
        }
        
        UnspawnAll(go.GetComponent<ReusableObject>());
    }

    public void UnspawnAll(ReusableObject reusable) {
        if (reusable == null) {
            throw new ArgumentNullException();
        }

        string name = reusable.name;
        if (!pools.ContainsKey(name)) {
            throw new Exception(name + " not belonging to any pool!");
        }
        
        pools[name].UnspawnAll();
    }

    public void UnspawnAll() {
        foreach (var pool in pools.Values) {
            pool.UnspawnAll();
        }
    }

    public override void Dispose() {
        pools.Clear();
        gameObject = null;
        
        base.Dispose();
    }
}