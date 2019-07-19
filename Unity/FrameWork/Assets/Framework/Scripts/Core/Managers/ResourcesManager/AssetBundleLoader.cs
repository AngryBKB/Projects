using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public class AssetBundleLoader : AssetLoader {
    private readonly string assetBundlePath;
    private readonly AssetBundleManifest manifest;
    private readonly Dictionary<string, AssetBundle> loadedAssetBundles = new Dictionary<string, AssetBundle>();

    public AssetBundleLoader() {
        assetBundlePath = Application.streamingAssetsPath + "/AssetBundles/";
        string manifestPath = assetBundlePath + "AssetBundles";
        AssetBundle assetBundle = AssetBundle.LoadFromFile(manifestPath);
        manifest = assetBundle.LoadAsset<AssetBundleManifest>("AssetBundleManifest");
    }

    public override Object LoadAsset(string path, Type type) {
        path = path.ToLower();
        if (!loadedAssetBundles.TryGetValue(path, out AssetBundle assetBundle)) {
            assetBundle = AssetBundle.LoadFromFile(assetBundlePath + path);
            loadedAssetBundles.Add(path, assetBundle);
        }

        LoadAllDependencies(path);
        
        return assetBundle.LoadAsset(path.Substring(path.LastIndexOf('/') + 1), type);
    }

    public override AssetRequest LoadAssetAsync(string path, Type type) {
        path = path.ToLower();
        if (!loadedAssetBundles.TryGetValue(path, out AssetBundle assetBundle)) {
            assetBundle = AssetBundle.LoadFromFile(assetBundlePath + path);
            loadedAssetBundles.Add(path, assetBundle);
        }

        LoadAllDependencies(path);
        
        AssetBundleRequest request = PoolManager.Instance.Get<AssetBundleRequest>();
        request.Init(assetBundle.LoadAssetAsync(path.Substring(path.LastIndexOf('/') + 1), type));
        return request;
    }

    private void LoadAllDependencies(string assetBundleName) {
        string[] dependencies = manifest.GetAllDependencies(assetBundleName);
        foreach (var dependency in dependencies) {
            if (!loadedAssetBundles.ContainsKey(dependency)) {
                AssetBundle assetBundle = AssetBundle.LoadFromFile(assetBundlePath + dependency);
                loadedAssetBundles.Add(dependency, assetBundle);
            }
        }
    }

    public override void UnloadAsset(Asset asset, bool unloadAllLoadedObjects) {
        if (loadedAssetBundles.TryGetValue(asset.path, out var assetBundle)) {
            assetBundle.Unload(unloadAllLoadedObjects);
        }
    }

    public override void Dispose() {
        PoolManager.Instance.ReleaseAll<AssetBundleRequest>();
    }
}