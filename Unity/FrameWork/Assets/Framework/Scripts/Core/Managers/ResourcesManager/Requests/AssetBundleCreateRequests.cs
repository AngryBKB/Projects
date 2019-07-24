using System.Collections.Generic;
using UnityEngine;

public class AssetBundleCreateRequests : ReusableClass {
    public AssetBundle assetBundle { get; private set; }
    private readonly List<AssetBundleCreateRequest> requests = new List<AssetBundleCreateRequest>();

    private Callback<AssetBundle> _completed;
    public event Callback<AssetBundle> completed {
        add {
            if (isDone) {
                value(assetBundle);
            }
            else {
                _completed += value;
            }
        }
        remove { _completed -= value; }
    }

    private int doneCount;
    public int DoneCount {
        get { return doneCount;}
        set {
            doneCount = value;
            if (doneCount == requests.Count) {
                _completed?.Invoke(assetBundle);
            }
        }
    }

    public float progress {
        get {
            if (requests.Count == 0 || assetBundle != null) {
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
            if (assetBundle == null) {
                return false;
            }
            
            foreach (var request in requests) {
                if (!request.isDone) {
                    return false;
                }
            }

            return true;
        }
    }

    protected override void OnSpawn(params object[] args) {
        assetBundle = null;
        doneCount = 0;
        requests.Clear();
        
        if (args.Length > 0 && args[0] is AssetBundle bundle) {
            assetBundle = bundle;
        }
    }

    public void Add(AssetBundleCreateRequest request) {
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

    private AssetBundleCreateRequests() {
        
    }
}