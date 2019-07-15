using System;
using UnityEngine;
using System.Collections.Generic;
using Object = UnityEngine.Object;

public class ObjectPool {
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
    
    private readonly List<ReusableObject> reusables = new List<ReusableObject>();

    public ObjectPool(GameObject prefab, string name, Transform parent) {
        if (prefab == null || string.IsNullOrEmpty(name) || parent == null) {
            throw new ArgumentNullException();
        }

        if (prefab.GetComponent<IReusable>() == null) {
            throw new Exception(prefab.name + " is not a reusable object!");
        }
        
        this.prefab = prefab;
        this.parent = parent;
        this.name = name;
    }

    public ReusableObject Spawn() {
        //TODO optimize
        ReusableObject reusable = reusables.Find(usable => !usable.activeSelf);

        if (reusable == null) {
            reusable = Object.Instantiate(prefab, parent).GetComponent<ReusableObject>();
            reusable.name = name;
            reusable.pool = PoolHashCode;
            reusables.Add(reusable);
        }

        reusable.transform.SetParent(null);
        reusable.activeSelf = true;
        reusable.OnSpawn();
        return reusable;
    }

    public void Unspawn(ReusableObject reusable) {
        if (reusable.name != name || reusable.pool != PoolHashCode) {
            throw new Exception(reusable.name + $" not belonging to this pool({name})");
        }
        
        ResetReusable(reusable);
    }

    public void UnspawnAll() {
        reusables.ForEach(ResetReusable);
    }

    private void ResetReusable(ReusableObject reusable) {
        if (!reusable.activeSelf) {
            return;
        }
        
        reusable.OnUnspawn();
        reusable.transform.SetParent(parent);
        reusable.activeSelf = false;
    }
}