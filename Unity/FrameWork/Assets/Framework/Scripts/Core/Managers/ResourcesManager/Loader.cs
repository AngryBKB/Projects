using System;
using UnityEngine;
using Object = UnityEngine.Object;

public interface ILoader {
    Object LoadAsset(string path, Type type);

    AssetRequest LoadAssetAsync(string path, Type type);

    void UnloadAsset(Asset asset, bool unloadAllLoadedObjects);

    AsyncOperation UnloadUnusedAssets();

    void Dispose();

    //void UnloadAllAssetBundles(bool unloadAllObjects);
}

public abstract class AssetLoader : ILoader {
    public abstract Object LoadAsset(string path, Type type);
    
    public abstract AssetRequest LoadAssetAsync(string path, Type type);
    
    public abstract void UnloadAsset(Asset asset, bool unloadAllLoadedObjects);

    public virtual AsyncOperation UnloadUnusedAssets() {
        return Resources.UnloadUnusedAssets();
    }

    public virtual void Dispose() {
        
    }
}