using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

public class AssetBundleLoader : AssetLoader {
    private string assetBundlePath;
    private AssetBundleManifest manifest;
    private readonly Dictionary<string, AssetBundlePathMap> assetBundlePathMaps = new Dictionary<string, AssetBundlePathMap>();
    private readonly Dictionary<string, AssetBundleCreateRequestInfo> loadingAssetBundles = new Dictionary<string, AssetBundleCreateRequestInfo>();
    private readonly Dictionary<string, AssetBundleInfo> loadedAssetBundles = new Dictionary<string, AssetBundleInfo>();

    public AssetBundleLoader() {
        assetBundlePath = Application.streamingAssetsPath + "/AssetBundles/";
        string manifestPath = assetBundlePath + "AssetBundles";
        AssetBundle assetBundle = AssetBundle.LoadFromFile(manifestPath);
        manifest = assetBundle.LoadAsset<AssetBundleManifest>("AssetBundleManifest");

        byte[] configBytes = AssetBundle.LoadFromFile(assetBundlePath + "assetbundleconfig").LoadAsset<TextAsset>("AssetBundleConfig").bytes;
        BinaryBuffer buffer = new BinaryBuffer(configBytes);
        while (buffer.CanRead()) {
            AssetBundlePathMap temp = new AssetBundlePathMap {
                path = buffer.ReadString(), assetBundleName = buffer.ReadString(), assetName = buffer.ReadString()
            };

            assetBundlePathMaps.Add(temp.path, temp);
        }
        
#if UNITY_EDITOR
        GameManager.Instance.AddCoroutine(Update());
#endif
    }

#if UNITY_EDITOR
    private System.Collections.IEnumerator Update() {
        while (true) {
            System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder();
            if (manifest != null) {
                stringBuilder.Append("manifest: " + manifest.name + "\n");
            }

            stringBuilder.Append("[AssetBundle Loader:LoadedAssetBundles] total: " + (AssetBundle.GetAllLoadedAssetBundles().Count() - 1) + "\n");
            foreach (var loaded in loadedAssetBundles.Values) {
                stringBuilder.Append("bundle: " + loaded.path + "   ref: " + loaded.Ref + "\n");
            }

            stringBuilder.Append("-------------------------------------------------\n");
            stringBuilder.Append("[AssetBundle Loader:LoadingAssetBundles] total: " + loadingAssetBundles.Count + "\n");
            foreach (var assetName in loadingAssetBundles.Keys) {
                stringBuilder.Append("bundle: " + assetName);
            }

            GameManager.Instance.assetBundleContent = stringBuilder.ToString().TrimEnd('\n');
            yield return null;
        }
    }
#endif

    public override Object LoadAsset(string path, Type type) {
        if (assetBundlePathMaps.TryGetValue(path, out var pathMap)) {
            List<string> assetBundleNames = new List<string> {pathMap.assetBundleName};
            assetBundleNames.AddRange(manifest.GetAllDependencies(pathMap.assetBundleName));
            DoLoadAssetBundles(assetBundleNames);
            return loadedAssetBundles[pathMap.assetBundleName].assetBundle.LoadAsset(pathMap.assetName, type);
        }

        return null;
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
        if (assetBundlePathMaps.TryGetValue(path, out var pathMap)) {
            AssetBundleCreateRequests requests = null;
            if (loadedAssetBundles.ContainsKey(pathMap.assetBundleName)) {
                requests = PoolManager.Instance.GetClass<AssetBundleCreateRequests>(loadedAssetBundles[pathMap.assetBundleName].assetBundle);
            }

            List<string> assetNames = new List<string> {pathMap.assetBundleName};
            assetNames.AddRange(manifest.GetAllDependencies(pathMap.assetBundleName));
            DoLoadAssetBundlesAsync(assetNames, ref requests);
            return PoolManager.Instance.GetClass<AssetBundleRequest>(pathMap.assetName, type, requests);
        }

        return null;
    }

    private void DoLoadAssetBundlesAsync(IEnumerable<string> assetBundleNames, ref AssetBundleCreateRequests requests) {
        if (requests == null) {
            requests = PoolManager.Instance.GetClass<AssetBundleCreateRequests>();
        }
        
        foreach (var assetBundleName in assetBundleNames) {
            if (!loadedAssetBundles.TryGetValue(assetBundleName, out var assetBundleInfo)) {
                AssetBundleCreateRequest createRequest;
                if (!loadingAssetBundles.ContainsKey(assetBundleName)) {
                    createRequest = AssetBundle.LoadFromFileAsync(assetBundlePath + assetBundleName);
                    createRequest.completed += _ => {
                        var info = loadingAssetBundles[assetBundleName];
                        loadingAssetBundles.Remove(assetBundleName);

                        if (createRequest.assetBundle != null) {
                            assetBundleInfo =
                                PoolManager.Instance.GetClass<AssetBundleInfo>(assetBundleName, createRequest.assetBundle);
                            assetBundleInfo.Retain(info.count);
                            loadedAssetBundles.Add(assetBundleName, assetBundleInfo);
                        }
                        
                        PoolManager.Instance.ReleaseClass(info);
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
            }
            else {
                assetBundleInfo.Retain();
            }
        }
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
        PoolManager.Instance.ReleaseAllClass<AssetBundleCreateRequests>();
        PoolManager.Instance.ReleaseAllClass<AssetBundleRequest>();
        PoolManager.Instance.ReleaseAllClass<AssetBundleInfo>();
        AssetBundle.UnloadAllAssetBundles(true);

        assetBundlePath = "";
        manifest = null;
        assetBundlePathMaps.Clear();
        loadedAssetBundles.Clear();
        loadingAssetBundles.Clear();
    }

    private class AssetBundleInfo : ReferenceCounter {
        public string path { get; private set; }
        public AssetBundle assetBundle { get; private set; }

        protected override void OnSpawn(params object[] args) {
            base.OnSpawn();
            path = (string) args[0];
            assetBundle = (AssetBundle) args[1];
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

    private class AssetBundlePathMap {
        public string path;
        public string assetBundleName;
        public string assetName;
    }
}