using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

public class AssetBundleLoader : AssetLoader {
    private readonly string assetBundlePath;
    private readonly AssetBundleManifest manifest;
    private readonly Dictionary<string, int> loadingAssetBundles = new Dictionary<string, int>();
    private readonly Dictionary<string, AssetBundleInfo> loadedAssetBundles = new Dictionary<string, AssetBundleInfo>();

    public AssetBundleLoader() {
        assetBundlePath = Application.streamingAssetsPath + "/AssetBundles/";
        string manifestPath = assetBundlePath + "AssetBundles";
        AssetBundle assetBundle = AssetBundle.LoadFromFile(manifestPath);
        manifest = assetBundle.LoadAsset<AssetBundleManifest>("AssetBundleManifest");
#if UNITY_EDITOR
        GameManager.Instance.AddCoroutine(Update());
#endif
    }
    
#if UNITY_EDITOR
    private System.Collections.IEnumerator Update() {
        while (true) {
            if (Input.GetKey(KeyCode.F2) == false) {
                System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder();
                stringBuilder.Append("[AssetBundleLoader] total: " + AssetBundle.GetAllLoadedAssetBundles().Count() + "\n");
                stringBuilder.Append("bundle[manifest]: " + manifest.name + "\n");
                foreach (var loaded in loadedAssetBundles.Values) {
                    stringBuilder.Append("bundle: " + loaded.path + "   count: " + loaded.Count + "\n");
                }

                GameManager.Instance.assetBundleContent = new System.Text.RegularExpressions.Regex(@"[\s\S]*(?=\n)$").Match(stringBuilder.ToString()).Value;
            }

            yield return null;
        }
    }
#endif

    public override Object LoadAsset(string path, Type type) {
        path = path.ToLower();
        if (!loadedAssetBundles.TryGetValue(path, out AssetBundleInfo assetBundleInfo)) {
            AssetBundle assetBundle = AssetBundle.LoadFromFile(assetBundlePath + path);
            assetBundleInfo = PoolManager.Instance.GetClass<AssetBundleInfo>(path, assetBundle);
            loadedAssetBundles.Add(path, assetBundleInfo);
        }
        
        assetBundleInfo.Retain();

        LoadAllDependencies(path);
        
        return assetBundleInfo.assetBundle.LoadAsset(path.Substring(path.LastIndexOf('/') + 1), type);
    }

    private void LoadAllDependencies(string assetBundleName) {
        string[] dependencies = manifest.GetAllDependencies(assetBundleName);
        foreach (var dependency in dependencies) {
            if (!loadedAssetBundles.TryGetValue(dependency, out var assetBundleInfo)) {
                AssetBundle assetBundle = AssetBundle.LoadFromFile(assetBundlePath + dependency);
                assetBundleInfo = PoolManager.Instance.GetClass<AssetBundleInfo>(dependency, assetBundle);
                loadedAssetBundles.Add(dependency, assetBundleInfo);
            }
            assetBundleInfo.Retain();
        }
    }

    public override AssetRequest LoadAssetAsync(string path, Type type) {
        path = path.ToLower();
        if (!loadedAssetBundles.TryGetValue(path, out AssetBundleInfo assetBundleInfo)) {
            AssetBundle assetBundle = AssetBundle.LoadFromFile(assetBundlePath + path);
            assetBundleInfo = PoolManager.Instance.GetClass<AssetBundleInfo>(path, assetBundle);
            loadedAssetBundles.Add(path, assetBundleInfo);
        }

        assetBundleInfo.Retain();
        
        List<AsyncOperation> operations = LoadAllDependenciesAsync(path);

        AsyncOperation operation =
            assetBundleInfo.assetBundle.LoadAssetAsync(path.Substring(path.LastIndexOf('/') + 1), type);
        operations.Add(operation);
        return PoolManager.Instance.GetClass<AssetBundleRequest>(operations);
    }

    private List<AsyncOperation> LoadAllDependenciesAsync(string assetBundleName) {
        List<AsyncOperation> operations = new List<AsyncOperation>();
        string[] dependencies = manifest.GetAllDependencies(assetBundleName);
        foreach (var dependency in dependencies) {
            if (!loadedAssetBundles.TryGetValue(dependency, out var assetBundleInfo)) {
                if (!loadingAssetBundles.ContainsKey(dependency)) {
                    AssetBundleCreateRequest createRequest =
                        AssetBundle.LoadFromFileAsync(assetBundlePath + dependency);
                    createRequest.completed += _ => {
                        assetBundleInfo =
                            PoolManager.Instance.GetClass<AssetBundleInfo>(dependency, createRequest.assetBundle);
                        int count = loadingAssetBundles[dependency];
                        for (int i = 0; i < count; i++) {
                            assetBundleInfo.Retain();
                        }

                        loadingAssetBundles.Remove(dependency);
                        loadedAssetBundles.Add(dependency, assetBundleInfo);
                    };
                    
                    operations.Add(createRequest);
                    loadingAssetBundles.Add(dependency, 1);
                }
                else {
                    loadingAssetBundles[dependency] += 1;
                }
            }
            else {
                assetBundleInfo.Retain();
            }
        }

        return operations;
    }

    public override void UnloadAsset(Asset asset) {
        string path = asset.path.ToLower();
        if (loadedAssetBundles.TryGetValue(path, out var assetBundleInfo)) {
            if (assetBundleInfo.Release()) {
                loadedAssetBundles.Remove(path);
                PoolManager.Instance.ReleaseClass(assetBundleInfo);
                UnloadAllDependencies(path);
            }
        }
    }

    private void UnloadAllDependencies(string assetBundleName) {
        string[] dependencies = manifest.GetAllDependencies(assetBundleName);
        foreach (var dependency in dependencies) {
            if (loadedAssetBundles.TryGetValue(dependency, out var assetBundleInfo)) {
                if (assetBundleInfo.Release()) {
                    loadedAssetBundles.Remove(dependency);
                    PoolManager.Instance.ReleaseClass(assetBundleInfo);
                }
            }
        }
    }

    public override void Dispose() {
    #if UNITY_EDITOR
        GameManager.Instance.RemoveCoroutine(Update());
    #endif
        PoolManager.Instance.ReleaseAllClass<AssetBundleRequest>();
        PoolManager.Instance.ReleaseAllClass<AssetBundleInfo>();
        AssetBundle.UnloadAllAssetBundles(true);
        loadedAssetBundles.Clear();
    }

    private class AssetBundleInfo : ReferenceCounter {
        public string path { get; private set; }
        public AssetBundle assetBundle { get; private set; }

        protected override void OnSpawn(params object[] args) {
            base.OnSpawn();
            path = args[0] as string;
            assetBundle = args[1] as AssetBundle;
        }

        private AssetBundleInfo() {
            
        }

        protected override void OnZeroReference() {
            assetBundle.Unload(true);
        }
    }
}