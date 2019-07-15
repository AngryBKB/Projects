using System;
using UnityEngine;
using System.Collections.Generic;

public class ClassPool {
    private readonly string name;
    private readonly Type type;
    private readonly List<ReusableClass> reusables = new List<ReusableClass>();

    public int Count { get { return reusables.Count; } }

    public ClassPool(string name, Type type) {
        this.name = name;
        this.type = type;
    }

    public ReusableClass Get() {
        ReusableClass reusable = reusables.Find(usable => !usable.activeSelf);
        if (reusable == null) {
            reusable = Activator.CreateInstance(type) as ReusableClass;
            if (reusable == null) {
                Debug.LogError("[Class Pool]Create reusable class failed! type: " + type);
                return null;
            }
            
            reusable.poolName = name;
            reusables.Add(reusable);
        }

        reusable.activeSelf = true;
        reusable.OnSpawn();
        return reusable;
    }

    public void Release(ReusableClass reusable) {
        if (reusable.poolName != name) {
            throw new Exception("[Class Pool]" + reusable.poolName + $" not belonging to this class pool({name})");
        }

        ResetReusable(reusable);
    }

    public void ReleaseAll() {
        reusables.ForEach(ResetReusable);
    }

    private void ResetReusable(ReusableClass reusable) {
        reusable.OnUnspawn();
        reusable.activeSelf = false;
    }
}