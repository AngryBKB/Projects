using System;
using UnityEngine;
using System.Collections.Generic;

public class ClassPool {
    private readonly string name;
    private readonly Type type;

    public int Count { get { return allReusables.Count; } }
    
    private readonly List<ReusableClass> allReusables = new List<ReusableClass>();
    private readonly Stack<ReusableClass> inactiveReusables = new Stack<ReusableClass>();

    public ClassPool(string name, Type type) {
        this.name = name;
        this.type = type;
    }

    public ReusableClass Get() {
        ReusableClass reusable;
        if (inactiveReusables.Count > 0) {
            reusable = inactiveReusables.Pop();
        }
        else {
            reusable = Activator.CreateInstance(type) as ReusableClass;
            if (reusable == null) {
                Debug.LogError("[Class Pool]Create reusable class failed! type: " + type);
                return null;
            }
            
            reusable.poolName = name;
            allReusables.Add(reusable);
        }

        reusable.Spawn();
        return reusable;
    }

    public void Release(ReusableClass reusable) {
        if (reusable.poolName != name) {
            throw new Exception("[Class Pool]" + reusable.poolName + $" not belonging to this class pool({name})");
        }
        
        if (!reusable.isActive) {
            Debug.LogWarning("[Object Pool]" + reusable + " already inactive!");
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

    private void ResetReusable(ReusableClass reusable) {
        reusable.Unspawn();
        inactiveReusables.Push(reusable);
    }
}