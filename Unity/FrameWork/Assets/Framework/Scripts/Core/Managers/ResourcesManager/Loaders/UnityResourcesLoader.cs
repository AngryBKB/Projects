using System;
using UnityEngine;
using Object = UnityEngine.Object;

public class UnityResourcesLoader : AssetLoader {
    public override T LoadAsset<T>(string path) {
        return (T) Resources.Load(path, typeof(T));
    }

    public override AssetRequest LoadAssetAsync<T>(string path) {
        AsyncOperation operation = Resources.LoadAsync(path, typeof(T));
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