using System.Collections;
using UnityEngine;

namespace Framework.Core
{
    public class ReusableObjectParam
    {
        public Transform parent;
        public object[] args;
    }
    
    public class ReusableObjectOperation : Operation
    {
        public ReusableObject reusable { get; private set; }
        private ReusableObjectParam param;
        internal readonly ObjectPool pool;
        private bool isDispose;
        
        private Callback<ReusableObjectOperation> onComplete;

        public event Callback<ReusableObjectOperation> OnComplete
        {
            add
            {
                if (!MoveNext())
                {
                    value.SInvoke(this);
                }
                else
                {
                    onComplete += value;
                }
            }
            remove { onComplete -= value; }
        }

        internal ReusableObjectOperation(ObjectPool pool)
        {
            this.pool = pool;
        }

        internal void Init(ReusableObjectParam inParam)
        {
            param = inParam;
            isDispose = false;
        }

        internal void SetAsset(Asset asset)
        {
            asset.OnComplete += _ =>
            {
                if (asset.isError)
                {
                    isError = true;
                }
                else if (asset.prefab == null)
                {
                    Log.Error($"asset is not GameObject{asset.name}");
                    isError = true;
                }
                else
                {
                    reusable = Object.Instantiate(asset.prefab).GetComponent<ReusableObject>();
                    if (reusable == null)
                    {
                        Log.Error($"GameObject is not ReusableObject");
                        isError = true;
                    }
                    else
                    {
                        isDone = true;
                        reusable.Init(pool);
                        Spawn();
                    }
                }

                if (isError)
                {
                    pool.Release(this);
                }

                onComplete.SInvoke(this);
            };
        }

        internal void Spawn()
        {
            reusable.SetParent(param?.parent, false);
            reusable.Spawn(param?.args);
            
            if (isDispose)
            {
                pool?.Release(this);
            }
        }

        public void Unspawn()
        {
            isDispose = true;
            if (reusable)
            {
                reusable.Unspawn();
            }
        }
    }
}