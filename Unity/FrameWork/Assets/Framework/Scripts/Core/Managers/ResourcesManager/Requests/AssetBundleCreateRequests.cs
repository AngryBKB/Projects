using System.Collections.Generic;
using UnityEngine;

public class AssetBundleCreateRequests : ReusableClass {
    private readonly List<AssetBundleCreateRequest> requests = new List<AssetBundleCreateRequest>();

    private Callback<AssetBundle> _completed;
    public event Callback<AssetBundle> completed {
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
        request.completed += _ =>  DoneCount++;
    }

    private AssetBundleCreateRequests() {
        
    }
}