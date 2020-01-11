using System;
using UnityEngine;

public class UnityResourcesLoader : AssetLoader {
    public override T LoadAsset<T>(string path) {
        return (T) Resources.Load(path, typeof(T));
    }

    public override AssetRequest LoadAssetAsync(string path, Type type) {
        AsyncOperation operation = Resources.LoadAsync(path, type);
        return PoolManager.Instance.GetClass<ResourceRequest>(path.Substring(path.LastIndexOf('/') + 1), operation);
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