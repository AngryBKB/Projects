using System;
using UnityEngine;
using System.Collections.Generic;
using Object = UnityEngine.Object;

public class ObjectPool {
    private readonly GameObject prefab;
    private readonly Transform parent;
    private readonly string name;

    private int poolCode = -1;
    public int PoolCode {
        get {
            if (poolCode == -1) {
                poolCode = GetHashCode();
            }

            return poolCode;
        }
    }
    
    public int Count { get { return reusables.Count; } }
    
    private readonly List<ReusableObject> reusables = new List<ReusableObject>();

    public ObjectPool(GameObject prefab, string name, Transform parent) {
        if (prefab == null || string.IsNullOrEmpty(name) || parent == null) {
            throw new ArgumentNullException();
        }

        if (prefab.GetComponent<ReusableObject>() == null) {
            throw new Exception("[Object Pool]" + prefab.name + " is not a reusable object!");
        }
        
        this.prefab = prefab;
        this.parent = parent;
        this.name = name;
    }

    public ReusableObject Get() {
        //TODO optimize
        ReusableObject reusable = reusables.Find(usable => !usable.activeSelf);

        if (reusable == null) {
            reusable = Object.Instantiate(prefab, parent).GetComponent<ReusableObject>();
            reusable.name = name;
            reusable.pool = PoolCode;
            reusables.Add(reusable);
        }

        reusable.transform.SetParent(null);
        reusable.name = prefab.name;
        reusable.activeSelf = true;
        reusable.OnSpawn();
        return reusable;
    }

    public void Release(ReusableObject reusable) {
        if (reusable.pool != PoolCode) {
            Debug.LogError("[Object Pool]" + reusable.name + $" not belonging to this object pool({name})");
            return;
        }
        
        ResetReusable(reusable);
    }

    public void ReleaseAll() {
        reusables.ForEach(ResetReusable);
    }

    private void ResetReusable(ReusableObject reusable) {
        reusable.OnUnspawn();
        reusable.transform.SetParent(parent);
        reusable.name = name;
        reusable.activeSelf = false;
    }
}