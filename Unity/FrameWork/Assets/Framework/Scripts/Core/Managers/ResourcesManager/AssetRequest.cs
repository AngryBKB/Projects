using System;
using UnityEngine;
using Object = UnityEngine.Object;

public abstract class AssetRequest : ReusableClass {
    public Object asset { get; protected set; }

    public float progress {
        get {
            return asyncOperation?.progress ?? 0;
        }
    }

    public bool isDone {
        get {
            return asyncOperation != null && asyncOperation.isDone;
        }
    }

    public event Action<AsyncOperation> completed {
        add { asyncOperation.completed += value; }
        remove { asyncOperation.completed -= value; }
    }

    protected AsyncOperation asyncOperation;

    protected AssetRequest() {
        
    }

    public abstract void Init(AsyncOperation operation);

    protected override void OnSpawn(params object[] args) {
        asset = null;
        asyncOperation = null;
    }
}

public class AssetBundleRequest : AssetRequest {
    public override void Init(AsyncOperation operation) {
        if (!(operation is UnityEngine.AssetBundleRequest request)) {
            throw new Exception("Create AssetBundleRequest failed! " + asyncOperation);
        }

        asyncOperation = operation;
        asset = request.asset;
    }

    private AssetBundleRequest() {
        
    }
}

public class ResourceRequest : AssetRequest {
    public override void Init(AsyncOperation operation) {
        if (!(operation is UnityEngine.ResourceRequest request)) {
            throw new Exception("Create ResourceRequest failed! " + asyncOperation);
        }

        asyncOperation = operation;
        asset = request.asset;
    }

    private ResourceRequest() {
        
    }
}