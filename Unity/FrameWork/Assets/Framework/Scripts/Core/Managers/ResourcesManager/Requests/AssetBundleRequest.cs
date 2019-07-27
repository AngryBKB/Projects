using System;
using System.Collections.Generic;
using UnityEngine;

public class AssetBundleRequest : AssetRequest {
    public bool error { get; private set; }
    
    public Type type { get; private set; }
    
    public AssetBundle assetBundle { get; private set; }
    
    //private AssetBundleCreateRequests requests;
    
    private readonly List<AssetBundleCreateRequest> requests = new List<AssetBundleCreateRequest>();
    
    private int doneCount;
    public int DoneCount {
        get { return doneCount; }
        set {
            doneCount = value;
            if (doneCount == requests.Count) {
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
        requests.Add(request);
        if (requests.Count == 1 && assetBundle == null) {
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
        requests.Clear();
        base.OnUnspawn();
    }

    private AssetBundleRequest() {

    }
}