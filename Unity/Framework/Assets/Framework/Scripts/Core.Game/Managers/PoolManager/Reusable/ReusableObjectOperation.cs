using Framework.Logger;
using UnityEngine;

namespace Framework.Core.Game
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
                isDone = true;
                if (asset.isError)
                {
                    isError = true;
                }
                else
                {
                    var prefab = asset.gameObject;
                    if (prefab == null)
                    {
                        isError = true;
                        Log.ErrorFormat("asset is not GameObject {0}", asset.name);
                    }
                    else
                    {
                        var instance = Object.Instantiate(prefab);
                        reusable = instance.GetComponent<ReusableObject>();
                        if (reusable == null)
                        {
                            isError = true;
                            Object.Destroy(instance);
                            Log.Error("GameObject is not ReusableObject");
                        }
                        else
                        {
                            reusable.Init(pool);
                            Spawn();
                        }
                    }
                }

                if (isError)
                {
                    pool.Release(this);
                }

                InvokeComplete();
            };
        }

        internal void Spawn()
        {
            if (param != null)
            {
                reusable.SetParent(param.parent, false);
                reusable.Spawn(param.args);
            }

            if (isDispose)
            {
                pool?.Release(this);
            }
        }

        internal void Unspawn()
        {
            isDispose = true;
            if (reusable)
            {
                reusable.Unspawn();
            }
        }
    }
}