using UnityEngine;

public class Asset : RefCounter {
    public int id {
        get { return asset == null ? 0 : asset.GetInstanceID(); }
    }

    public string path { get; private set; }
    
    public Object asset { get; private set; }

    protected override void OnSpawn(params object[] args) {
        path = args[0] as string;
        asset = args[1] as Object;
    }

    protected override void OnUnspawn() {
        path = "";
        asset = null;
        
        base.OnUnspawn();
    }

    private Asset() {
        
    }

    protected override void OnZeroReference() {

    }
}