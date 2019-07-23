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