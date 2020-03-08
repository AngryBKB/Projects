using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.Core {
    public sealed class ObjectPool : IPool {
        private GameObject prefab;
        private Transform parent;
        public string name { get; private set; }
        public int count { get { return allReusables.Count; } }
    
        private readonly List<ReusableObject> allReusables = new List<ReusableObject>();
        private readonly Stack<ReusableObject> inactiveReusables = new Stack<ReusableObject>();

        public ObjectPool(GameObject prefab, string name, Transform parent) {
            if (prefab == null || string.IsNullOrEmpty(name) || parent == null) {
                throw new ArgumentNullException();
            }

            if (prefab.GetComponent<ReusableObject>() == null) {
                throw new Exception("[Object Pool:ObjectPool] " + prefab.name + " is not a reusable object!");
            }
        
            this.name = name;
            this.prefab = prefab;
            this.parent = parent;
        }

        public ReusableObject Get(params object[] args) {
            ReusableObject reusable;
            if (inactiveReusables.Count > 0) {
                reusable = inactiveReusables.Pop();
            }
            else {
                reusable = Object.Instantiate(prefab, parent).GetComponent<ReusableObject>();
                reusable.Init(this);
                allReusables.Add(reusable);
            }
        
            reusable.transform.SetParent(null);
#if UNITY_EDITOR
            reusable.name = prefab.name;
#endif
            reusable.Spawn(args);
            return reusable;
        }

        public void Release(ReusableObject reusable) {
            if (reusable.pool != this) {
                throw new Exception("[Object Pool:Release] " + reusable.name + $" not belonging to this object pool({name})");
            }

            if (!reusable.isActive) {
                Log.Warning("[Object Pool:Release] " + reusable.name + " already released!");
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
            foreach (var reusable in allReusables) {
                Object.Destroy(reusable.gameObject);
            }

            Object.Destroy(parent.gameObject);
            ResourcesManager.Instance.UnloadAsset(prefab);
            
            name = "";
            prefab = null;
            parent = null;
            allReusables.Clear();
            inactiveReusables.Clear();
        }

        private void ResetReusable(ReusableObject reusable) {
            reusable.Unspawn();
            inactiveReusables.Push(reusable);
            reusable.transform.SetParent(parent);
#if UNITY_EDITOR
            reusable.name = name;
#endif
        }
    
#if UNITY_EDITOR
        public override string ToString() {
            System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder();
            stringBuilder.Append("name: " + name + "  all: " + count + "   inactive: " + inactiveReusables.Count + "\n");
            return stringBuilder.ToString();
        }
#endif
    }
}