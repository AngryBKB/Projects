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
        if (args != null && args.Length > 0) {
            gameObject = args[0] as GameObject;
        }

        if (gameObject == null) {
            if ((gameObject = GameObject.Find("PoolManager")) == null) {
                gameObject = new GameObject("PoolManager");
            }
            
            Object.DontDestroyOnLoad(gameObject);
        }
        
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
        GameObject go = ResourcesManager.Load<GameObject>(name);
        if (go != null) {
            Transform parent = gameObject.transform.Find(name);
            if (parent == null) {
                parent = new GameObject(name + "s").transform;
                parent.SetParent(gameObject.transform);
            }
            Pool pool = new Pool(go, name, parent);
            pools.Add(name, pool);
        }
        else {
            throw new LoadAssetFailedException("prefab", name);
        }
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
        if (pools.ContainsKey(name)) {
            pools[name].Unspawn(reusable);
        }
        else {
            throw new Exception(name + " not belonging to any pool!");
        }
    }

    public override void Dispose() {
        pools.Clear();
        gameObject = null;
        
        base.Dispose();
    }
}