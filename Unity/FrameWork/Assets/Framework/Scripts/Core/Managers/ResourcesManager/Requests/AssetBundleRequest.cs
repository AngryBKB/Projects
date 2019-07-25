using System;
using UnityEngine;

public class AssetBundleRequest : AssetRequest {
    public bool error { get; private set; }
    private AssetBundleCreateRequests requests;
    
    public override float progress {
        get {
            float res;
            if (!requests.isDone) {
                res = requests.progress * 0.5f;
            }
            else if (assetOperation != null) {
                res = 0.5f + assetOperation.progress * 0.5f;
            }
            else {
                res = 0.5f;
            }

            return res;
        }
    }

    public override bool isDone {
        get {
            return  error || requests.isDone && assetOperation != null && assetOperation.isDone;
        }
    }

    protected override void OnSpawn(params object[] args) {
        error = false;
        if (args == null || args.Length == 0) {
            error = true;
            return;
        }
        
        name = (string) args[0];
        Type type = (Type) args[1];
        requests = (AssetBundleCreateRequests) args[2];
        requests.completed += assetBundle => {
            if (assetBundle == null) {
                error = true;
                _completed?.Invoke(asset);
            }
            else {
                assetOperation = assetBundle.LoadAssetAsync(name, type);
                assetOperation.completed += _ => {
                    asset = ((UnityEngine.AssetBundleRequest)assetOperation).asset;
                    _completed?.Invoke(asset);
                };
            }
        };
    }

    protected override void OnUnspawn() {
        if (requests != null) {
            PoolManager.Instance.ReleaseClass(requests);
            requests = null;
        }

        base.OnUnspawn();
    }

    private AssetBundleRequest() {

    }
}