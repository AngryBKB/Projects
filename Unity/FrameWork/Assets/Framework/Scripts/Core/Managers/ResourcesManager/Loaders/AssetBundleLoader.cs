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
            DoLoadAssetBundles(GetAllNeedAssetBundleNames(pathMap.assetBundleName));
            return loadedAssetBundles[pathMap.assetBundleName].assetBundle.LoadAsset(pathMap.assetName, type);
        }
        else {
            Debug.LogError($"[AssetBundle Loader:LoadAsset] not exist AssetBundle for path({path})");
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
            
            DoLoadAssetBundlesAsync(GetAllNeedAssetBundleNames(pathMap.assetBundleName), ref requests);
            return PoolManager.Instance.GetClass<AssetBundleRequest>(pathMap.assetName, type, requests);
        }
        else {
            Debug.LogError($"[AssetBundle Loader:LoadAssetAsync] not exist AssetBundle for path({path})");
        }

        return PoolManager.Instance.GetClass<AssetBundleRequest>();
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
                    createRequest.completed += _ => OnAssetBundleLoaded(assetBundleName, createRequest.assetBundle);
                    var createRequestInfo = PoolManager.Instance.GetClass<AssetBundleCreateRequestInfo>(1, createRequest);
                    loadingAssetBundles.Add(assetBundleName, createRequestInfo);
                }
                else {
                    var createRequestInfo = loadingAssetBundles[assetBundleName];
                    createRequestInfo.count += 1;
                    createRequest = createRequestInfo.createRequest;
                }
                
                requests.Add(createRequest);
            }
            else {
                assetBundleInfo.Retain();
            }
        }
    }

    private void OnAssetBundleLoaded(string assetBundleName, AssetBundle assetBundle) {
        var createRequestInfo = loadingAssetBundles[assetBundleName];
        loadingAssetBundles.Remove(assetBundleName);
        if (createRequestInfo.count == 0 && createRequestInfo.createRequest.assetBundle != null) {
            createRequestInfo.createRequest.assetBundle.Unload(true);
            PoolManager.Instance.ReleaseClass(createRequestInfo);
            return;
        }
        
        if (assetBundle != null) {
            var assetBundleInfo =  PoolManager.Instance.GetClass<AssetBundleInfo>(assetBundleName, assetBundle);
            assetBundleInfo.Retain(createRequestInfo.count);
            loadedAssetBundles.Add(assetBundleName, assetBundleInfo);
        }
        else {
            Debug.LogError($"[AssetBundle Loader:OnAssetBundleLoaded] load Asset Bundle failed! asset bundle name:{assetBundleName}");
        }
        
        PoolManager.Instance.ReleaseClass(createRequestInfo);
    }

    private IEnumerable<string> GetAllNeedAssetBundleNames(string assetBundleName) {
        List<string> res = new List<string> {assetBundleName};
        res.AddRange(manifest.GetAllDependencies(assetBundleName));
        return res;
    }

    public override void UnloadAsset(Asset asset) {
        if (assetBundlePathMaps.TryGetValue(asset.path, out var pathMap)) {
            DoUnloadAsset(GetAllNeedAssetBundleNames(pathMap.assetBundleName));
        }
    }

    private void DoUnloadAsset(IEnumerable<string> assetBundleNames) {
        foreach (var assetBundleName in assetBundleNames) {
            if (loadedAssetBundles.TryGetValue(assetBundleName, out var assetBundleInfo)) {
                if (assetBundleInfo.Release()) {
                    loadedAssetBundles.Remove(assetBundleName);
                    PoolManager.Instance.ReleaseClass(assetBundleInfo);
                }
            }

            if (loadingAssetBundles.TryGetValue(assetBundleName, out var createRequestInfo)) {
                if (createRequestInfo.count == 0) {
                    Debug.LogWarning("[AssetBundle Loader:DoUnloadAsset] the count of AssetBundleCreateRequestInfo is already zero!");
                    continue;
                }
                
                createRequestInfo.count -= 1;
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

        protected override void OnUnspawn() {
            path = "";
            assetBundle = null;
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

        protected override void OnUnspawn() {
            count = 0;
            createRequest = null;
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