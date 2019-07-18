using System;
using UnityEngine;
using Object = UnityEngine.Object;

public class UnityResourcesLoader : AssetLoader {
    public override Object LoadAsset(string path) {
        return Resources.Load(path);
    }

    public override AssetRequest LoadAssetAsync(string path) {
        ResourceRequest request = PoolManager.Instance.Get<ResourceRequest>();
        request.Init(Resources.LoadAsync(path));
        return request;
    }

    public override void UnloadAsset(Asset asset, bool unloadAllLoadedObjects) {
        Resources.UnloadAsset(asset.asset);
    }

    public override void Dispose() {
        PoolManager.Instance.ReleaseAll<ResourceRequest>();
    }
}