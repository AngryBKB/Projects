using System;
using UnityEngine;

public class AssetBundleRequest : AssetRequest {
    private AssetBundleCreateRequests requests;
    
    public override float progress {
        get {
            float res;
            if (requests == null) {
                res = assetOperation.progress;
            }
            else {
                if (!requests.isDone) {
                    res = requests.progress * 0.5f;
                }
                else if (assetOperation != null) {
                    res = 0.5f + assetOperation.progress * 0.5f;
                }
                else {
                    res = 0.5f;
                }
            }

            return res;
        }
    }

    public override bool isDone {
        get {
            bool done = assetOperation != null && assetOperation.isDone;
            return requests == null ? done : requests.isDone && done;
        }
    }

    protected override void OnSpawn(params object[] args) {
        base.OnSpawn(args);
        name = (string) args[0];
        Type type = (Type) args[1];
        
        Callback<AssetBundle> _ = assetBundle => {
            UnityEngine.AssetBundleRequest request = assetBundle.LoadAssetAsync(name, type);
            assetOperation = request;
            asset = request.asset;
            assetOperation.completed += __ => _completed?.Invoke(asset);
        };
        
        if (args[2] is AssetBundle bundle) {
            _(bundle);
        }
        else if (args[2] is AssetBundleCreateRequests createRequests) {
            requests = createRequests;
            requests.completed += _;
        }
    }

    protected override void OnUnspawn() {
        PoolManager.Instance.ReleaseClass(requests);
        base.OnUnspawn();
    }

    private AssetBundleRequest() {

    }
}