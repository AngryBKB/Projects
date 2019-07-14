using System;
using UnityEngine;
using Object = UnityEngine.Object;

public class UnityResourcesLoader : AssetLoader {
    public override void Init() {
        
    }

    public override Object LoadAsset(string path, Type type) {
        return Resources.Load(path, type);
    }

    public override void LoadAssetAsync(string path, Type type, Callback<Object> onLoaded) {
        ResourceRequest request = Resources.LoadAsync(path, type);
        request.completed += operation => onLoaded?.Invoke(request.asset);
    }

    public override void UnloadAsset(Object asset) {
        Resources.UnloadAsset(asset);
    }

    public override void UnloadUnusedAssets() {
        Resources.UnloadUnusedAssets();
    }
}