using System;
using UnityEngine;
using System.Collections.Generic;
using Object = UnityEngine.Object;

public class PoolManager : Manager<PoolManager> {
    private GameObject gameObject;
    private readonly Dictionary<string, Pool> pools = new Dictionary<string, Pool>();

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

    public T Spawn<T>(string name) where T : class, IReusable {
        if (!pools.ContainsKey(name)) {
            CreatePool(name);
        }

        return pools[name].Spawn() as T;
    }

    public GameObject Spawn(string name) {
        if (!pools.ContainsKey(name)) {
            CreatePool(name);
        }

        return pools[name].Spawn().gameObject;
    }

    private void CreatePool(string name) {
        Transform parent = gameObject.transform.Find(name + "s");
        if (parent == null) {
            parent = new GameObject(name + "s").transform;
            parent.SetParent(gameObject.transform);
        }
        
        Pool pool = new Pool(ResourcesManager.Load<GameObject>(name), name, parent);
        pools.Add(name, pool);
    }

    public void Unspawn(GameObject go) {
        if (go == null) {
            throw new Exception("null game object not allowed to unspawn into pool!");
        }
        
        Unspawn(go.GetComponent<IReusable>());
    }

    public void Unspawn(IReusable reusable) {
        if (reusable == null) {
            throw new Exception("null reusable object not allowed to unspawn into pool!");
        }

        string name = reusable.name;
        if (!pools.ContainsKey(name)) {
            throw new Exception(name + " not belonging to any pool!");
        }
        
        pools[name].Unspawn(reusable);
    }

    public void UnspawnAll(GameObject go) {
        if (go == null) {
            throw new Exception("null game object not allowed to unspawn into pool!");
        }
        
        UnspawnAll(go.GetComponent<IReusable>());
    }

    public void UnspawnAll(IReusable reusable) {
        if (reusable == null) {
            throw new Exception("null reusable object not allowed to unspawn into pool!");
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