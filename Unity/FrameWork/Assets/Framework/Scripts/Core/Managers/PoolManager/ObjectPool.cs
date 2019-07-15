using System;
using UnityEngine;
using System.Collections.Generic;
using Object = UnityEngine.Object;

public class ObjectPool {
    private readonly GameObject prefab;
    private readonly Transform parent;
    private readonly string name;
    private int index;
    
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
//        ReusableObject reusable = reusables.Find(usable => !usable.activeSelf);
//        if (reusable == null) {
//            reusable = Object.Instantiate(prefab, parent).GetComponent<ReusableObject>();
//            reusable.poolName = name;
//            reusables.Add(reusable);
//        }

        ReusableObject reusable;
        if (index > 0) {
            reusable = reusables[0];
        }
        else {
            reusable = Object.Instantiate(prefab, parent).GetComponent<ReusableObject>();
            reusable.poolName = name;
            reusables.Add(reusable);
        }

        reusable.transform.SetParent(null);
        reusable.name = prefab.name;
        reusable.activeSelf = true;
        reusable.OnSpawn();
        return reusable;
    }

    public void Release(ReusableObject reusable) {
        if (reusable.poolName != name) {
            throw new Exception("[Object Pool]" + reusable.name + $" not belonging to this object pool({name})");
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