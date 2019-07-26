using System;
using UnityEngine;
using Object = UnityEngine.Object;

public interface ILoader {
    T LoadAsset<T>(string path) where T : Object;

    AssetRequest LoadAssetAsync<T>(string path) where T : Object;

    void UnloadAsset(Asset asset);

    AsyncOperation UnloadUnusedAssets();

    void Dispose();
}

public abstract class AssetLoader : ILoader {
    public abstract T LoadAsset<T>(string path) where T : Object;

    public abstract AssetRequest LoadAssetAsync<T>(string path) where T : Object;
    
    public abstract void UnloadAsset(Asset asset);

    public virtual AsyncOperation UnloadUnusedAssets() {
        return Resources.UnloadUnusedAssets();
    }

    public virtual void Dispose() {
        
    }
}