using UnityEngine;

public class Asset : ReferenceCounter {
    public int id {
        get { return asset == null ? 0 : asset.GetInstanceID(); }
    }

    public string path { get; private set; }
    
    public Object asset { get; private set; }

    protected override void OnSpawn(params object[] args) {
        base.OnSpawn();
        path = args[0] as string;
        asset = args[1] as Object;
    }

    protected override void OnUnspawn() {
        path = "";
        asset = null;
    }

    private Asset() {
        
    }

    protected override void OnZeroReference() {

    }
}