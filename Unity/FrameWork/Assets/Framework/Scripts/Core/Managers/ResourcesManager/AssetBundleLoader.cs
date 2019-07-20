using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

public class AssetBundleLoader : AssetLoader {
    private readonly string assetBundlePath;
    private readonly AssetBundleManifest manifest;
    private readonly Dictionary<string, AssetBundleCreateRequestInfo> loadingAssetBundles = new Dictionary<string, AssetBundleCreateRequestInfo>();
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
                stringBuilder.Append("[AssetBundleLoader] total: " + AssetBundle.GetAllLoadedAssetBundles().Count() +
                                     "\n");
                stringBuilder.Append("bundle[manifest]: " + manifest.name + "\n");
                foreach (var loaded in loadedAssetBundles.Values) {
                    stringBuilder.Append("bundle: " + loaded.path + "   count: " + loaded.Count + "\n");
                }

                GameManager.Instance.assetBundleContent = new System.Text.RegularExpressions.Regex(@"[\s\S]*(?=\n)$")
                    .Match(stringBuilder.ToString()).Value;
            }

            yield return null;
        }
    }
#endif

    public override Object LoadAsset(string path, Type type) {
        path = path.ToLower();
        DoLoadAssetBundles(manifest.GetAllDependencies(path).Concat(new[] {path}));
        return loadedAssetBundles[path].assetBundle.LoadAsset(path.Substring(path.LastIndexOf('/') + 1), type);
    }

    private void DoLoadAssetBundles(IEnumerable<string> assetBundleNames) {
        foreach (var assetBundleName in assetBundleNames) {
            if (!loadedAssetBundles.TryGetValue(assetBundleName, out var assetBundleInfo)) {
                AssetBundle assetBundle = AssetBundle.LoadFromFile(assetBundlePath + assetBundleName);
                assetBundleInfo = PoolManager.Instance.GetClass<AssetBundleInfo>(assetBundleName, assetBundle);
                loadedAssetBundles.Add(assetBundleName, assetBundleInfo);
            }

            assetBundleInfo.Retain();
        }
    }

    public override AssetRequest LoadAssetAsync(string path, Type type) {
        path = path.ToLower();
        string assetName = path.Substring(path.LastIndexOf('/') + 1);
        var isLoaded = DoLoadAssetBundlesAsync(new[]{path}.Concat(manifest.GetAllDependencies(path)), out var requests);
        return isLoaded ? PoolManager.Instance.GetClass<AssetBundleRequest>(true, assetName, type, loadedAssetBundles[path].assetBundle)
            : PoolManager.Instance.GetClass<AssetBundleRequest>(false, assetName, type, requests);
    }

    private bool DoLoadAssetBundlesAsync(IEnumerable<string> assetBundleNames, out AssetBundleCreateRequests requests) {
        bool isLoaded = true;
        requests = PoolManager.Instance.GetClass<AssetBundleCreateRequests>();
        foreach (var assetBundleName in assetBundleNames) {
            if (!loadedAssetBundles.TryGetValue(assetBundleName, out var assetBundleInfo)) {
                AssetBundleCreateRequest createRequest;
                if (!loadingAssetBundles.ContainsKey(assetBundleName)) { 
                    createRequest = AssetBundle.LoadFromFileAsync(assetBundlePath + assetBundleName);
                    createRequest.completed += _ => {
                        assetBundleInfo =
                            PoolManager.Instance.GetClass<AssetBundleInfo>(assetBundleName, createRequest.assetBundle);
                        var info = loadingAssetBundles[assetBundleName];
                        for (int i = 0; i < info.count; i++) {
                            assetBundleInfo.Retain();
                        }

                        loadingAssetBundles.Remove(assetBundleName);
                        PoolManager.Instance.ReleaseClass(info);
                        loadedAssetBundles.Add(assetBundleName, assetBundleInfo);
                    };
                    
                    var createRequestInfo = PoolManager.Instance.GetClass<AssetBundleCreateRequestInfo>(1, createRequest);
                    loadingAssetBundles.Add(assetBundleName, createRequestInfo);
                }
                else {
                    var info = loadingAssetBundles[assetBundleName];
                    info.count++;
                    createRequest = info.createRequest;
                }
                
                requests.Add(createRequest);
                isLoaded = false;
            }
            else {
                assetBundleInfo.Retain();
            }
        }

        return isLoaded;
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
        PoolManager.Instance.ReleaseAllClass<AssetBundleCreateRequests>();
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

    private class AssetBundleCreateRequestInfo : ReusableClass {
        public int count;

        public AssetBundleCreateRequest createRequest;

        protected override void OnSpawn(params object[] args) {
            count = (int) args[0];
            createRequest = (AssetBundleCreateRequest) args[1];
        }

        private AssetBundleCreateRequestInfo() {
            
        }
    }
}