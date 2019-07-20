using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

public abstract class AssetRequest : ReusableClass {
    public Object asset { get; protected set; }

    public virtual float progress {
        get {
            return assetOperation?.progress ?? 0;
        }
    }

    public virtual bool isDone {
        get {
            return assetOperation != null && assetOperation.isDone;
        }
    }

    public event Action<AsyncOperation> completed {
        add { assetOperation.completed += value; }
        remove { assetOperation.completed -= value; }
    }

    protected AsyncOperation assetOperation;

    protected override void OnUnspawn() {
        asset = null;
        assetOperation = null;
    }
}

public class AssetBundleRequest : AssetRequest {
    private List<AsyncOperation> dependencyOperations;

    public override float progress {
        get {
            float pro = assetOperation.progress;
            foreach (var operation in dependencyOperations) {
                pro += operation.progress;
            }

            return pro / (dependencyOperations.Count + 1);
        }
    }

    public override bool isDone {
        get {
            if (!assetOperation.isDone) {
                return false;
            }
            
            foreach (var operation in dependencyOperations) {
                if (!operation.isDone) {
                    return false;
                }
            }

            return true;
        }
    }

    protected override void OnSpawn(params object[] args) {
        base.OnSpawn(args);
        assetOperation = (AsyncOperation) args[0];
        dependencyOperations = (List<AsyncOperation>)args[1];
        if (!(assetOperation is UnityEngine.AssetBundleRequest request)) {
            throw new Exception("Create AssetBundleRequest failed! " + assetOperation);
        }
        
        asset = request.asset;
    }

    protected override void OnUnspawn() {
        base.OnUnspawn();
        dependencyOperations = null;
    }

    private AssetBundleRequest() {

    }
}

public class ResourceRequest : AssetRequest {
    protected override void OnSpawn(params object[] args) {
        base.OnSpawn(args);
        AsyncOperation operation = args[0] as AsyncOperation;
        if (!(operation is UnityEngine.ResourceRequest request)) {
            throw new Exception("Create ResourceRequest failed! " + operation);
        }

        assetOperation = operation;
        asset = request.asset;
    }

    private ResourceRequest() {
        
    }
}