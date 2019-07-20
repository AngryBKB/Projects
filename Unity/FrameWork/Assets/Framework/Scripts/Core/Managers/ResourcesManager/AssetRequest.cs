using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public abstract class AssetRequest : ReusableClass {
    public string name { get; protected set; }
    
    public Object asset { get; protected set; }

    protected AsyncOperation assetOperation;

    public virtual float progress {
        get { return 0; }
    }

    public virtual bool isDone {
        get { return false; }
    }

    protected Action<Object> _completed;
    public event Action<Object> completed {
        add { _completed += value; }
        remove { _completed -= value; }
    }


    protected override void OnUnspawn() {
        name = "";
        asset = null;
        assetOperation = null;
    }
}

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
            if (requests == null) {
                return assetOperation != null && assetOperation.isDone;
            }

            return requests.isDone && assetOperation != null && assetOperation.isDone;
        }
    }

    protected override void OnSpawn(params object[] args) {
        base.OnSpawn(args);
        bool isLoaded = (bool)args[0];
        name = (string) args[1];
        Type type = (Type) args[2];
        
        Action<AssetBundle> _ = assetBundle => {
            UnityEngine.AssetBundleRequest request = assetBundle.LoadAssetAsync(name, type);
            assetOperation = request;
            asset = request.asset;
            assetOperation.completed += __ => {
                _completed?.Invoke(asset);
            };
        };
        
        if (isLoaded) {
            _((AssetBundle) args[3]);
        }
        else {
            requests = (AssetBundleCreateRequests) args[3];
            requests.completed += assetBundle => { _(assetBundle); };
        }
    }

    protected override void OnUnspawn() {
        base.OnUnspawn();
        PoolManager.Instance.ReleaseClass(requests);
    }

    private AssetBundleRequest() {

    }
}

public class ResourceRequest : AssetRequest {
    public override float progress {
        get { return assetOperation?.progress ?? 0; }
    }

    public override bool isDone {
        get { return assetOperation?.isDone ?? false; }
    }
    
    protected override void OnSpawn(params object[] args) {
        base.OnSpawn(args);
        name = (string)args[0];
        UnityEngine.ResourceRequest request = (UnityEngine.ResourceRequest)args[1];
        
        assetOperation = request;
        asset = request.asset;
        assetOperation.completed += _ => { _completed?.Invoke(asset); };
    }

    private ResourceRequest() {
        
    }
}

public class AssetBundleCreateRequests : ReusableClass {
    private readonly List<AssetBundleCreateRequest> requests = new List<AssetBundleCreateRequest>();

    private Action<AssetBundle> _completed;
    public event Action<AssetBundle> completed {
        add { _completed += value; }
        remove { _completed -= value; }
    }

    private int doneCount;
    public int DoneCount {
        get { return doneCount;}
        set {
            doneCount = value;
            if (doneCount == requests.Count) {
                _completed?.Invoke(requests[0].assetBundle);
            }
        }
    }

    public float progress {
        get {
            if (requests.Count == 0) {
                return 1;
            }
            
            float res = 0;
            foreach (var request in requests) {
                res += request.progress;
            }

            return res / requests.Count;
        }
    }

    public bool isDone {
        get {
            foreach (var request in requests) {
                if (!request.isDone) {
                    return false;
                }
            }

            return true;
        }
    }

    protected override void OnSpawn(params object[] args) {
        doneCount = 0;
        requests.Clear();
    }

    public void Add(AssetBundleCreateRequest request) {
        requests.Add(request);
        request.completed += _ => { DoneCount++; };
    }

    private AssetBundleCreateRequests() {
        
    }
}