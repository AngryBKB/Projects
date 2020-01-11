using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AssetBundleLoader : AssetLoader {
    private string assetBundleRootPath;
    private AssetBundleManifest manifest;
    private readonly Dictionary<string, AssetBundleRecorder> assetBundleRecorders = new Dictionary<string, AssetBundleRecorder>();
    private readonly Dictionary<string, AssetBundleCreateRequestInfo> loadingAssetBundles = new Dictionary<string, AssetBundleCreateRequestInfo>();
    private readonly Dictionary<string, AssetBundleInfo> loadedAssetBundles = new Dictionary<string, AssetBundleInfo>();

    public AssetBundleLoader() {
        assetBundleRootPath = PathHelper.AssetBundleRootPath;
        var assetBundle = AssetBundle.LoadFromFile(PathHelper.AssetBundleManifestAssetBundleName);
        manifest = assetBundle.LoadAsset<AssetBundleManifest>("AssetBundleManifest");
        
        assetBundle = AssetBundle.LoadFromFile(GetAssetBundlePath(PathHelper.AssetBundleRecorderAssetBundleName));
        var configBytes = assetBundle.LoadAsset<TextAsset>(PathHelper.AssetBundleRecorderAssetName).bytes;
        var buffer = new BinaryBuffer(configBytes);
        while (buffer.CanRead()) {
            var temp = new AssetBundleRecorder {
                path = buffer.ReadString(),
                assetName = buffer.ReadString(),
                assetBundleName = buffer.ReadString(),
                type =  buffer.ReadString()
            };

            assetBundleRecorders.Add(temp.path, temp);
        }

        assetBundle.Unload(true);
        
#if UNITY_EDITOR
        coroutineContent = GameManager.Instance.AddCoroutine(UpdateContent());
#endif
    }

#if UNITY_EDITOR
    private Coroutine coroutineContent;
    private System.Collections.IEnumerator UpdateContent() {
        while (true) {
            System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder();
            if (manifest != null) {
                stringBuilder.Append("manifest: " + manifest.name + "\n");
            }

            stringBuilder.Append("[AssetBundle Loader:LoadedAssetBundles] total: " + (AssetBundle.GetAllLoadedAssetBundles().Count() - 1) + "\n");
            foreach (var loaded in loadedAssetBundles.Values) {
                stringBuilder.Append("bundle: " + loaded.name + "   ref: " + loaded.refCount + "\n");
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

    public override T LoadAsset<T>(string path) {
        if (assetBundleRecorders.TryGetValue(path, out var recorder)) {
            if (recorder.type == typeof(T).FullName) {
                if (DoLoadAssetBundles(GetAllRelevantAssetBundleNames(recorder.assetBundleName))) {
                    return loadedAssetBundles[recorder.assetBundleName].assetBundle.LoadAsset<T>(recorder.assetName);
                }

                return null;
            }

            Debug.LogError($"[AssetBundle Loader:LoadAsset] asset({path}) type({recorder.type}) not match load type({typeof(T)})");
            return null;
        }

        Log.Error($"[AssetBundle Loader:LoadAsset] not exist asset bundle for path({path})");
        return null;
    }

    private bool DoLoadAssetBundles(IEnumerable<string> assetBundleNames) {
        var caches = new List<AssetBundleInfo>();
        foreach (var assetBundleName in assetBundleNames) {
            if (!loadedAssetBundles.TryGetValue(assetBundleName, out var assetBundleInfo)) {
                var assetBundle = AssetBundle.LoadFromFile(GetAssetBundlePath(assetBundleName));
                if (assetBundle == null) {
                    Log.Error($"[AssetBundle Loader:DoLoadAssetBundles] load asset bundle file({assetBundleName}) failed!");
                    foreach (var cache in caches.Where(c => c.Release())) {
                        loadedAssetBundles.Remove(cache.name);
                    }
                    
                    return false;
                }
                
                assetBundleInfo = PoolManager.Instance.GetClass<AssetBundleInfo>(assetBundleName, assetBundle);
                loadedAssetBundles.Add(assetBundleName, assetBundleInfo);
            }

            assetBundleInfo.Retain();
            caches.Add(assetBundleInfo);
        }

        return true;
    }

    public override AssetRequest LoadAssetAsync(string path, Type type) {
        if (assetBundleRecorders.TryGetValue(path, out var recorder)) {
            if (recorder.type == type.FullName) {
                loadedAssetBundles.TryGetValue(recorder.assetBundleName, out var assetBundle);
                var request = PoolManager.Instance.GetClass<AssetBundleRequest>(recorder.assetName, type, assetBundle);
                DoLoadAssetBundlesAsync(GetAllRelevantAssetBundleNames(recorder.assetBundleName), request);
                return request;
            }
            
            Debug.LogError($"[AssetBundle Loader:LoadAssetAsync] asset({path}) type({recorder.type}) not match load type({type})");
            return null;
        }

        Log.Error($"[AssetBundle Loader:LoadAssetAsync] not exist asset bundle for path({path})");
        return null;
    }

    private void DoLoadAssetBundlesAsync(IEnumerable<string> assetBundleNames, AssetBundleRequest request) {
        foreach (var assetBundleName in assetBundleNames) {
            if (!loadedAssetBundles.TryGetValue(assetBundleName, out var assetBundleInfo)) {
                AssetBundleCreateRequest createRequest;
                if (!loadingAssetBundles.ContainsKey(assetBundleName)) {
                    createRequest = AssetBundle.LoadFromFileAsync(GetAssetBundlePath(assetBundleName));
                    createRequest.completed += _ => OnAssetBundleLoaded(assetBundleName, createRequest.assetBundle);
                    var createRequestInfo = PoolManager.Instance.GetClass<AssetBundleCreateRequestInfo>(1, createRequest);
                    loadingAssetBundles.Add(assetBundleName, createRequestInfo);
                }
                else {
                    var createRequestInfo = loadingAssetBundles[assetBundleName];
                    createRequestInfo.count += 1;
                    createRequest = createRequestInfo.createRequest;
                }
                
                request.AddRequest(createRequest);
            }
            else {
                assetBundleInfo.Retain();
            }
        }
    }

    private void OnAssetBundleLoaded(string assetBundleName, AssetBundle assetBundle) {
        if (assetBundle == null) {
            Log.Error($"[AssetBundle Loader:OnAssetBundleLoaded] load asset bundle file({assetBundleName}) failed!");
            loadingAssetBundles.Remove(assetBundleName);
            return;
        }
        
        if (loadingAssetBundles.TryGetValue(assetBundleName, out var createRequestInfo)) {
            if (createRequestInfo.count != 0) {
                var assetBundleInfo = PoolManager.Instance.GetClass<AssetBundleInfo>(assetBundleName, assetBundle);
                assetBundleInfo.Retain(createRequestInfo.count);
                loadedAssetBundles.Add(assetBundleName, assetBundleInfo);
            }
            else {
                assetBundle.Unload(true);
            }

            loadingAssetBundles.Remove(assetBundleName);
            PoolManager.Instance.ReleaseClass(createRequestInfo);
        }
        else {
            Log.Warning($"[AssetBundle Loader:OnAssetBundleLoaded] loading asset bundles not contains the asset bundle name: {assetBundleName}, and the loaded asset bundle will unload!");
            assetBundle.Unload(true);
        }
    }

    private string GetAssetBundlePath(string assetBundleName) {
        return $"{assetBundleRootPath}/{assetBundleName}";
    }

    private IEnumerable<string> GetAllRelevantAssetBundleNames(string assetBundleName) {
        var assetBundleNames = new List<string> {assetBundleName};
        assetBundleNames.AddRange(manifest.GetAllDependencies(assetBundleName));
        return assetBundleNames;
    }

    public override void UnloadAsset(Asset asset) {
        if (assetBundleRecorders.TryGetValue(asset.path, out var recorder)) {
           var assetBundleNames = GetAllRelevantAssetBundleNames(recorder.assetBundleName);
            foreach (var assetBundleName in assetBundleNames) {
                if (loadedAssetBundles.TryGetValue(assetBundleName, out var assetBundleInfo) && assetBundleInfo.Release()) {
                    loadedAssetBundles.Remove(assetBundleName);
                    PoolManager.Instance.ReleaseClass(assetBundleInfo);
                }

                if (loadingAssetBundles.TryGetValue(assetBundleName, out var loadInfo)) {
                    loadInfo.count -= 1;
                    if (loadInfo.count == 0) {
                        loadingAssetBundles.Remove(assetBundleName);
                    }
                }
            }
        }
    }

    public override void Dispose() {
#if UNITY_EDITOR
        GameManager.Instance.RemoveCoroutine(coroutineContent);
        coroutineContent = null;
#endif
        PoolManager.Instance.ReleaseAllClass<AssetBundleRequest>();
        PoolManager.Instance.ReleaseAllClass<AssetBundleInfo>();
        AssetBundle.UnloadAllAssetBundles(true);

        manifest = null;
        assetBundleRecorders.Clear();
        loadedAssetBundles.Clear();
        loadingAssetBundles.Clear();
    }

    private class AssetBundleInfo : RefCounter {
        public string name { get; private set; }
        
        public AssetBundle assetBundle { get; private set; }

        protected override void OnSpawn(params object[] args) {
            name = (string) args[0];
            assetBundle = (AssetBundle) args[1];
        }

        protected override void OnUnspawn() {
            name = "";
            assetBundle = null;
            
            base.OnUnspawn();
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

    private class AssetBundleRecorder {
        public string path;        
        public string assetName;
        public string assetBundleName;
        public string type;
    }
}