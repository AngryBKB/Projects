using System;
using UnityEngine;
using Object = UnityEngine.Object;

public interface ILoader {
    Object LoadAsset(string path);

    AssetRequest LoadAssetAsync(string path);

    void UnloadAsset(Asset asset, bool unloadAllLoadedObjects);

    AsyncOperation UnloadUnusedAssets();

    void Dispose();

    //void UnloadAllAssetBundles(bool unloadAllObjects);
}

public abstract class AssetLoader : ILoader {
    public abstract Object LoadAsset(string path);
    
    public abstract AssetRequest LoadAssetAsync(string path);
    
    public abstract void UnloadAsset(Asset asset, bool unloadAllLoadedObjects);

    public virtual AsyncOperation UnloadUnusedAssets() {
        return Resources.UnloadUnusedAssets();
    }

    public virtual void Dispose() {
        
    }
}