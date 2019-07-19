using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public class AssetBundleLoader : AssetLoader {
    private readonly string assetBundlePath;
    private readonly AssetBundleManifest manifest;
    private readonly Dictionary<string, AssetBundleInfo> loadedAssetBundles = new Dictionary<string, AssetBundleInfo>();

    public AssetBundleLoader() {
        assetBundlePath = Application.streamingAssetsPath + "/AssetBundles/";
        string manifestPath = assetBundlePath + "AssetBundles";
        AssetBundle assetBundle = AssetBundle.LoadFromFile(manifestPath);
        manifest = assetBundle.LoadAsset<AssetBundleManifest>("AssetBundleManifest");
    }

    public override Object LoadAsset(string path, Type type) {
        path = path.ToLower();
        if (!loadedAssetBundles.TryGetValue(path, out AssetBundleInfo assetBundleInfo)) {
            AssetBundle assetBundle = AssetBundle.LoadFromFile(assetBundlePath + path);
            assetBundleInfo = new AssetBundleInfo {loader = this, path = path, assetBundle = assetBundle};
            loadedAssetBundles.Add(path, assetBundleInfo);
        }
        
        assetBundleInfo.Retain();

        LoadAllDependencies(path);
        
        return assetBundleInfo.assetBundle.LoadAsset(path.Substring(path.LastIndexOf('/') + 1), type);
    }

    public override AssetRequest LoadAssetAsync(string path, Type type) {
        path = path.ToLower();
        if (!loadedAssetBundles.TryGetValue(path, out AssetBundleInfo assetBundleInfo)) {
            AssetBundle assetBundle = AssetBundle.LoadFromFile(assetBundlePath + path);
            assetBundleInfo = new AssetBundleInfo {loader = this, path = path, assetBundle = assetBundle};
            loadedAssetBundles.Add(path, assetBundleInfo);
        }

        assetBundleInfo.Retain();
        
        LoadAllDependencies(path);
        
        AssetBundleRequest request = PoolManager.Instance.Get<AssetBundleRequest>();
        request.Init(assetBundleInfo.assetBundle.LoadAssetAsync(path.Substring(path.LastIndexOf('/') + 1), type));
        return request;
    }

    private void LoadAllDependencies(string assetBundleName) {
        string[] dependencies = manifest.GetAllDependencies(assetBundleName);
        foreach (var dependency in dependencies) {
            if (!loadedAssetBundles.TryGetValue(dependency, out var assetBundleInfo)) {
                AssetBundle assetBundle = AssetBundle.LoadFromFile(assetBundlePath + dependency);
                assetBundleInfo = new AssetBundleInfo {loader = this, path = dependency, assetBundle = assetBundle};
                loadedAssetBundles.Add(dependency, assetBundleInfo);
            }
            
            assetBundleInfo.Retain();
        }
    }

    public override void UnloadAsset(Asset asset) {
        if (loadedAssetBundles.TryGetValue(asset.path, out var assetBundleInfo)) {
            assetBundleInfo.Release();
        }
    }

    private void DoUnloadAsset(AssetBundleInfo assetBundleInfo) {
        assetBundleInfo.assetBundle.Unload(true);
        loadedAssetBundles.Remove(assetBundleInfo.path);
    }

    public override void Dispose() {
        PoolManager.Instance.ReleaseAll<AssetBundleRequest>();
    }

    private class AssetBundleInfo : ReferenceCounter {
        public AssetBundleLoader loader;
        public string path;
        public AssetBundle assetBundle;

        protected override void OnZeroReference() {
            loader.DoUnloadAsset(this);
        }
    }
}