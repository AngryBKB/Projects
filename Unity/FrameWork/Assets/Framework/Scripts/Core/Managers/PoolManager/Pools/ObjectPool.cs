using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.Core {
    internal sealed class ObjectPool : IPool, IEnumerator {
        public Asset asset { get; private set; }
        private Transform root;
        
        public string name { get; private set; }
        public int count => allReusables.Count;

        private readonly List<ReusableObject> allReusables = new List<ReusableObject>();
        private readonly Stack<ReusableObject> inactiveReusables = new Stack<ReusableObject>();

        public ObjectPool(Asset asset, string name, Transform root) {
            if (asset == null || string.IsNullOrEmpty(name)) {
                throw new ArgumentNullException();
            }

            this.name = name;
            this.asset = asset;
            this.root = root;
        }

        public ReusableObject Get(Transform parent, params object[] args) {
            ReusableObject reusable;
            if (inactiveReusables.Count > 0) {
                reusable = inactiveReusables.Pop();
            }
            else {
                reusable = Object.Instantiate(asset.prefab).GetComponent<ReusableObject>();
                reusable.Init(this);
                allReusables.Add(reusable);
            }
        
            reusable.transform.SetParent(parent);
            reusable.name = asset.prefab.name;
            reusable.Spawn(args);
            return reusable;
        }

        public void Release(ReusableObject reusable) {
            if (reusable.pool != this) {
                Log.Error($"[Object Pool:Release] {reusable.name} not belonging to this object pool({name})");
                return;
            }

            if (!reusable.isActive) {
                Log.Warning($"[Object Pool:Release] {reusable.name} already released!");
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

            if (root != null)
            {
                Object.Destroy(root.gameObject);
            }
            
            asset.Release();
            
            name = "";
            asset = null;
            root = null;
            allReusables.Clear();
            inactiveReusables.Clear();
        }

        private void ResetReusable(ReusableObject reusable) {
            reusable.Unspawn();
            inactiveReusables.Push(reusable);
            reusable.transform.SetParent(root);
            reusable.name = name;
        }
        
        public bool MoveNext() {
            return !asset.isDone;
        }

        public void Reset() {
            
        }

        public object Current {
            get { return null; }
        }
    
#if UNITY_EDITOR
        public override string ToString() {
           return $"name:{name}   all:{count}   inactive:{inactiveReusables.Count}";
        }
#endif
    }
}