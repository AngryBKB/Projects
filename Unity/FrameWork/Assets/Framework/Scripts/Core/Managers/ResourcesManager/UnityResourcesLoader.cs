using System;
using UnityEngine;
using Object = UnityEngine.Object;

public class UnityResourcesLoader : AssetLoader {
    public override Object LoadAsset(string path, Type type) {
        return Resources.Load(path, type);
    }

    public override AssetRequest LoadAssetAsync(string path) {
        ResourceRequest request = PoolManager.Instance.Get<ResourceRequest>();
        request.Init(Resources.LoadAsync(path));
        return request;
    }

    public override void UnloadAsset(Asset asset, bool unloadAllLoadedObjects) {
        Resources.UnloadAsset(asset.asset);
    }
}