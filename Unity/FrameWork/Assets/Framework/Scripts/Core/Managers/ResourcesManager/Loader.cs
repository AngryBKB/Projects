using System;
using UnityEngine;
using Object = UnityEngine.Object;

public interface ILoader {
    Object LoadAsset(string path, Type type);

    void LoadAssetAsync(string path, Type type, Callback<Object> onLoaded);

    void UnloadAsset(Asset asset, bool unloadAllLoadedObjects);

    AsyncOperation UnloadUnusedAssets();
    
   //void UnloadAllAssetBundles(bool unloadAllObjects);
}

public abstract class AssetLoader : ILoader {
    public abstract Object LoadAsset(string path, Type type);
    
    public abstract void LoadAssetAsync(string path, Type type, Callback<Object> onLoaded);
    
    public abstract void UnloadAsset(Asset asset, bool unloadAllLoadedObjects);

    public virtual AsyncOperation UnloadUnusedAssets() {
        return Resources.UnloadUnusedAssets();
    }
}