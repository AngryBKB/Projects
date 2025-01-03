using System;
using UnityEngine;
using System.Collections.Generic;
using Framework.Logger;
using Object = UnityEngine.Object;

namespace Framework.Core.Game
{
    internal sealed class ObjectPool : IPool
    {
        private Transform root;
        public Asset asset { get; private set; }
        public string name { get; private set; }

        public int count
        {
            get { return allOps.Count; }
        }

        private readonly List<ReusableObjectOperation> allOps = new List<ReusableObjectOperation>();
        private readonly Stack<ReusableObjectOperation> inactiveOps = new Stack<ReusableObjectOperation>();

        public ObjectPool(Asset asset, string name, Transform root)
        {
            if (asset == null || string.IsNullOrEmpty(name))
            {
                throw new ArgumentNullException();
            }

            this.asset = asset;
            this.name = name;
            this.root = root;
        }

        public ReusableObjectOperation Get(ReusableObjectParam param)
        {
            ReusableObjectOperation keeper;
            if (inactiveOps.Count > 0)
            {
                keeper = inactiveOps.Pop();
                keeper.Init(param);
                keeper.Spawn();
            }
            else
            {
                keeper = new ReusableObjectOperation(this);
                allOps.Add(keeper);
                keeper.Init(param);
                keeper.SetAsset(asset);
            }

            return keeper;
        }

        public void Release(ReusableObjectOperation op)
        {
            if (op == null)
            {
                return;
            }

            if (op.isError)
            {
                allOps.Remove(op);
            }
            else if (op.reusable == null)
            {
                op.Unspawn();
            }
            else
            {
                if (op.pool != this)
                {
                    Log.Error("{0} not belonging to this object pool({1})", op.reusable.name, name);
                    return;
                }

                if (!op.reusable.inUse)
                {
                    Log.Warning("{0} already released!", op.reusable.name);
                    return;
                }

                if (ResetReusable(op))
                {
                    allOps.Remove(op);
                }
            }
        }

        public void ReleaseAll()
        {
            inactiveOps.Clear();
            for (var i = 0; i < allOps.Count; i++)
            {
                var op = allOps[i];
                if (op.reusable.inUse)
                {
                    if (ResetReusable(op))
                    {
                        allOps.RemoveAt(i--);
                    }
                }
                else
                {
                    inactiveOps.Push(op);
                }
            }
        }

        public void ClearPool()
        {
            ReleaseAll();
            foreach (var op in allOps)
            {
                Object.Destroy(op.reusable.gameObject);
            }

            if (root != null)
            {
                Object.Destroy(root.gameObject);
            }

            asset.Release();

            name = "";
            root = null;
            asset = null;
            allOps.Clear();
        }

        private bool ResetReusable(ReusableObjectOperation op)
        {
            var isDestroyed = false;

            op.Unspawn();
            if (op.reusable.isDirty)
            {
                Object.Destroy(op.reusable.gameObject);
                isDestroyed = true;
            }
            else
            {
                inactiveOps.Push(op);
                op.reusable.SetParent(root);
                op.reusable.name = name;
            }

            return isDestroyed;
        }

#if UNITY_EDITOR
        public void ToString(System.Text.StringBuilder builder)
        {
            builder.AppendFormat("name:{0}   all:{1}   inactive:{2}\n", name, count, inactiveOps.Count);
        }
#endif
    }
}