using UnityEngine;

public class Asset : ReferenceCounter {
    public Object asset { get; }
    
    public string path { get; }

    public Asset(Object asset, string path) {
        this.asset = asset;
        this.path = path;
    }

    protected override void OnZeroReference() {
        //ResourcesManager.Instance.Unload(this);
    }
}