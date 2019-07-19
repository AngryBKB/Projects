using System;
using UnityEngine;
using Object = UnityEngine.Object;

public class UnityResourcesLoader : AssetLoader {
    public override Object LoadAsset(string path, Type type) {
        return Resources.Load(path, type);
    }

    public override AssetRequest LoadAssetAsync(string path, Type type) {
        ResourceRequest request = PoolManager.Instance.GetClass<ResourceRequest>();
        request.Init(Resources.LoadAsync(path, type));
        return request;
    }

    public override void UnloadAsset(Asset asset) {
        if (asset.asset is GameObject) {
            Resources.UnloadUnusedAssets();
        }
        else {
            Resources.UnloadAsset(asset.asset);
        }
    }

    public override void Dispose() {
        PoolManager.Instance.ReleaseAllClass<ResourceRequest>();
    }
}