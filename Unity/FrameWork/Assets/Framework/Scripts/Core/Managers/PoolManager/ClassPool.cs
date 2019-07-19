using System;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

public sealed class ClassPool : IPool {
    public string name { get; private set; }
    private Type type;

    public int Count { get { return allReusables.Count; } }
    
    private readonly List<ReusableClass> allReusables = new List<ReusableClass>();
    private readonly Stack<ReusableClass> inactiveReusables = new Stack<ReusableClass>();

    public ClassPool(string name, Type type) {
        ConstructorInfo info = type.GetConstructors(BindingFlags.Instance | BindingFlags.Public).First(ctr => ctr.GetParameters().Length == 0);
        if (info == null) {
            throw new Exception("Public Constructor() not found in " + type);
        }
        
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

            reusable.Init(this);
            allReusables.Add(reusable);
        }

        reusable.Spawn();
        return reusable;
    }

    public void Release(ReusableClass reusable) {
        if (reusable.pool != this) {
            throw new Exception("[Class Pool]" + reusable + $" not belonging to this class pool({name})");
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

    public void ClearPool() {
        ReleaseAll();

        name = "";
        type = null;
        allReusables.Clear();
        inactiveReusables.Clear();
    }

    private void ResetReusable(ReusableClass reusable) {
        reusable.Unspawn();
        inactiveReusables.Push(reusable);
    }
}