using System;
using UnityEngine;
using System.Collections.Generic;

public class ClassPool {
    private readonly Type type;
    private readonly List<ReusableClass> reusables = new List<ReusableClass>();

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

    public ClassPool(Type type) {
        this.type = type;
    }

    public ReusableClass Get() {
        ReusableClass reusable = reusables.Find(usable => !usable.activeSelf);
        if (reusable == null) {
            reusable = Activator.CreateInstance(type) as ReusableClass;
            if (reusable == null) {
                Debug.LogError("[Class Pool] Create reusable class failed! type: " + type);
                return null;
            }
            
            reusable.pool = PoolCode;
            reusables.Add(reusable);
        }

        reusable.activeSelf = true;
        reusable.OnSpawn();
        return reusable;
    }

    public void Release(ReusableClass reusable) {
        if (reusable.pool != PoolCode) {
            Debug.LogError(reusable.pool + $" not belonging to this class pool({PoolCode})");
            return;
        }

        ResetReusable(reusable);
    }

    public void ReleaseAll() {
        reusables.ForEach(ResetReusable);
    }

    private void ResetReusable(ReusableClass reusable) {
        if (!reusable.activeSelf) {
            return;
        }
        
        reusable.OnUnspawn();
        reusable.activeSelf = false;
    }
}