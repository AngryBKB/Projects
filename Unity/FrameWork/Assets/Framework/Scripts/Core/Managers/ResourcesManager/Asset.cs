using UnityEngine;

public class Asset : ReusableReferenceCounter {
    public Object asset;

    public string path;

    protected override void OnSpawn() {
        base.OnSpawn();
        asset = null;
        path = "";
    }

    private Asset() {
        
    }

    protected override void OnZeroReference() {
        ResourcesManager.Instance.Unload(this);
    }
}