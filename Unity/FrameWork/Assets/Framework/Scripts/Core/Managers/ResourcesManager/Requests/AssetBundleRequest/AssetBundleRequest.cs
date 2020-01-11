using System;
using System.Collections.Generic;
using UnityEngine;

public class AssetBundleRequest : AssetRequest {
    public bool error { get; private set; }
    public Type type { get; private set; }
    public AssetBundle assetBundle { get; private set; }
    public readonly List<AssetBundleInfo> loadedAssetBundles = new List<AssetBundleInfo>();
    private readonly List<AssetBundleCreateRequest> loadingAssetBundles = new List<AssetBundleCreateRequest>();
    
    private int doneCount;
    public int DoneCount {
        get { return doneCount; }
        set {
            doneCount = value;
            if (doneCount == loadingAssetBundles.Count) {
                if (assetBundle == null) {
                    error = true;
                    _completed?.Invoke(null);
                }
                else {
                    assetOperation = assetBundle.LoadAssetAsync(name, type);
                    assetOperation.completed += _ => {
                        asset = ((UnityEngine.AssetBundleRequest)assetOperation).asset;
                        _completed?.Invoke(asset);
                    };
                }
            }
        }
    }

    public override bool isDone {
        get {
            return  error || assetOperation != null && assetOperation.isDone;
        }
    }

    protected override void OnSpawn(params object[] args) {
        name = (string) args[0];
        type = (Type) args[1];
        assetBundle = (AssetBundle) args[2];
    }
    
    public void AddRequest(AssetBundleCreateRequest request) {
        loadingAssetBundles.Add(request);
        if (loadingAssetBundles.Count == 1 && assetBundle == null) {
            request.completed += _ => {
                assetBundle = request.assetBundle;
                DoneCount++;
            };
        }
        else {
            request.completed += _ =>  DoneCount++;
        }
    }

    protected override void OnUnspawn() {
        error = false;
        type = null;
        assetBundle = null;
        doneCount = 0;
        loadingAssetBundles.Clear();
        base.OnUnspawn();
    }

    private AssetBundleRequest() {

    }
}