using System;
using UnityEngine;
using System.Collections.Generic;
using Object = UnityEngine.Object;

public class ObjectPool {
    private readonly GameObject prefab;
    private readonly Transform parent;
    private readonly string name;
    
    public int Count { get { return allReusables.Count; } }
    
    private readonly List<ReusableObject> allReusables = new List<ReusableObject>();
    private readonly Stack<ReusableObject> inactiveReusables = new Stack<ReusableObject>();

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
        ReusableObject reusable;
        if (inactiveReusables.Count > 0) {
            reusable = inactiveReusables.Pop();
        }
        else {
            reusable = Object.Instantiate(prefab, parent).GetComponent<ReusableObject>();
            reusable.poolName = name;
            allReusables.Add(reusable);
        }
        
        reusable.name = prefab.name;
        reusable.Spawn();
        return reusable;
    }

    public void Release(ReusableObject reusable) {
        if (reusable.poolName != name) {
            throw new Exception("[Object Pool]" + reusable.name + $" not belonging to this object pool({name})");
        }

        if (!reusable.isActive) {
            Debug.LogWarning("[Object Pool]" + reusable.name + " already inactive!");
            return;
        }
        
        ResetReusable(reusable);
    }

    public void ReleaseAll() {
        inactiveReusables.Clear();
        allReusables.ForEach(reusable => {
            if (reusable.isActive) {
                ResetReusable(reusable);
            }
            else {
                inactiveReusables.Push(reusable);
            }
        });
    }

    private void ResetReusable(ReusableObject reusable) {
        reusable.Unspawn();
        reusable.transform.SetParent(parent);
        reusable.name = name;
        inactiveReusables.Push(reusable);
    }
}