using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

public abstract class AssetRequest : ReusableClass {
    public Object asset { get; protected set; }

    public virtual float progress {
        get {
            return asyncOperation?.progress ?? 0;
        }
    }

    public virtual bool isDone {
        get {
            return asyncOperation != null && asyncOperation.isDone;
        }
    }

    public event Action<AsyncOperation> completed {
        add { asyncOperation.completed += value; }
        remove { asyncOperation.completed -= value; }
    }

    protected AsyncOperation asyncOperation;

    protected override void OnUnspawn() {
        asset = null;
        asyncOperation = null;
    }
}

public class AssetBundleRequest : AssetRequest {
    private List<AsyncOperation> operations;

    public override float progress {
        get {
            float pro = 0;
            foreach (var operation in operations) {
                pro += operation.progress;
            }

            return pro / operations.Count;
        }
    }

    public override bool isDone {
        get {
            foreach (var operation in operations) {
                if (!operation.isDone) {
                    return false;
                }
            }

            return true;
        }
    }

    protected override void OnSpawn(params object[] args) {
        base.OnSpawn(args);
        operations = args[0] as List<AsyncOperation>;
        if (operations == null) {
            throw new ArgumentNullException();
        }

        AsyncOperation operation = operations.Last();
        if (!(operation is UnityEngine.AssetBundleRequest request)) {
            throw new Exception("Create AssetBundleRequest failed! " + asyncOperation);
        }

        asyncOperation = operation;
        asset = request.asset;
    }

    protected override void OnUnspawn() {
        base.OnUnspawn();
        operations = null;
    }

    private AssetBundleRequest() {

    }
}

public class ResourceRequest : AssetRequest {
    protected override void OnSpawn(params object[] args) {
        base.OnSpawn(args);
        AsyncOperation operation = args[0] as AsyncOperation;
        if (!(operation is UnityEngine.ResourceRequest request)) {
            throw new Exception("Create ResourceRequest failed! " + asyncOperation);
        }

        asyncOperation = operation;
        asset = request.asset;
    }

    private ResourceRequest() {
        
    }
}