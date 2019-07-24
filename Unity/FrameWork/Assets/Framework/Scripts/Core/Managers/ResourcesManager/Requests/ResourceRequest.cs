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
        assetOperation = (UnityEngine.ResourceRequest)args[1];
        assetOperation.completed += _ => {
            asset = ((UnityEngine.ResourceRequest)assetOperation).asset;
            _completed?.Invoke(asset);
        };
    }

    private ResourceRequest() {
        
    }
}