using System;
using UnityEngine;
using Object = UnityEngine.Object;

public class UnityResourcesLoader : AssetLoader {
    public override Object LoadAsset(string path, Type type) {
        return Resources.Load(path, type);
    }

    public override AsyncOperation LoadAssetAsync(string path, Type type) {
        return Resources.LoadAsync(path, type);
    }

    public override void UnloadAsset(Object asset) {
        Resources.UnloadAsset(asset);
    }

    public override void UnloadUnusedAssets() {
        Resources.UnloadUnusedAssets();
    }
}