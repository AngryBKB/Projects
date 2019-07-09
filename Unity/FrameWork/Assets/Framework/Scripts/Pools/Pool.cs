using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public class Pool {
    private readonly GameObject prefab;
    private readonly Transform parent;
    private readonly string name;

    private int poolHashCode = -1;
    public int PoolHashCode {
        get {
            if (poolHashCode == -1) {
                poolHashCode = GetHashCode();
            }

            return poolHashCode;
        }
    }
    
    private readonly List<IReusable> reusables = new List<IReusable>();

    public Pool(GameObject prefab, string name, Transform parent) {
        if (prefab == null) {
            throw new Exception("null prefab for pool is not allowed!");
        }

        if (string.IsNullOrEmpty(name)) {
            throw new Exception("null or empty name not allowed!");
        }

        if (prefab.GetComponent<IReusable>() == null) {
            throw new Exception(prefab.name + " is not a reusable object!");
        }
        
        this.prefab = prefab;
        this.parent = parent;
        this.name = name;
    }

    public IReusable Spawn() {
        IReusable reusable = null;
        foreach (var usable in reusables) {
            if (!usable.gameObject.activeSelf) {
                reusable = usable;
            }
        }

        if (reusable == null) {
            GameObject go = Object.Instantiate(prefab, parent);
            reusable = go.GetComponent<IReusable>();
            reusable.name = name;
            reusable.pool = PoolHashCode;
            reusables.Add(reusable);
        }

        reusable.transform.SetParent(null);
        reusable.gameObject.SetActive(true);
        reusable.OnSpawn();
        return reusable;
    }

    public void Unspawn(IReusable reusable) {
        if (reusable.name != name || reusable.pool != PoolHashCode) {
            throw new Exception(reusable.name + $" not belonging to this pool({prefab.name})");
        }
        
        ResetReusable(reusable);
    }

    public void UnspawnAll() {
        foreach (var reusable in reusables) {
            if (reusable.gameObject.activeSelf) {
                ResetReusable(reusable);
            }
        }
    }

    private void ResetReusable(IReusable reusable) {
        reusable.OnUnspawn();
        reusable.transform.SetParent(parent);
        reusable.gameObject.SetActive(false);
    }
}