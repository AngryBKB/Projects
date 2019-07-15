using System;
using Object = UnityEngine.Object;

public interface ILoader {
    void Init();
    
    Object LoadAsset(string path, Type type);

    void LoadAssetAsync(string path, Type type, Callback<Object> onLoaded);

    void UnloadAsset(Object asset);

    void UnloadUnusedAssets();
}

public abstract class AssetLoader : ILoader {
    public virtual void Init() {
        
    }

    public abstract Object LoadAsset(string path, Type type);
    
    public abstract void LoadAssetAsync(string path, Type type, Callback<Object> onLoaded);
    
    public abstract void UnloadAsset(Object asset);
    
    public abstract void UnloadUnusedAssets();
}