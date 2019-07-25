using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public sealed class ResourcesManager : Manager<ResourcesManager> {
    public AssetLoader assetLoader;
    private readonly Dictionary<int, Asset> assetIDMaps = new Dictionary<int, Asset>();
    private readonly Dictionary<string, Asset> sharedAssets = new Dictionary<string, Asset>();
    private readonly Dictionary<string, AssetAsyncLoadInfo> waitingLoadAssets = new Dictionary<string, AssetAsyncLoadInfo>();
    private readonly Dictionary<string, AssetAsyncLoadInfo> loadingAssets = new Dictionary<string, AssetAsyncLoadInfo>();
    
    private ResourcesManager() {
        
    }

    public override void Init(Callback callback, params object[] args) {
        assetLoader = new AssetBundleLoader();
        GameManager.Instance.AddCoroutine(DoLoadAsync());
        callback?.Invoke();
    }

    public IEnumerator DoLoadAsync() {
        while (true) {
            foreach (var loadInfo in waitingLoadAssets.Values) {
                loadInfo.request = assetLoader.LoadAssetAsync(loadInfo.path, typeof(Object));
                loadingAssets.Add(loadInfo.path, loadInfo);
            }
            
            waitingLoadAssets.Clear();

            List<string> loadedAssets = new List<string>();
            foreach (var loadInfo in loadingAssets.Values) {
                if (loadInfo.request.isDone) {
                    if (loadInfo.request.asset != null) {
                        Asset asset = PoolManager.Instance.GetClass<Asset>(loadInfo.path, loadInfo.request.asset);
                        assetIDMaps.Add(asset.asset.GetInstanceID(), asset);
                        sharedAssets.Add(loadInfo.path, asset);
                        for (int i = 0; i < loadInfo.types.Count; i++) {
                            Object obj = null;
                            if (asset.asset.GetType() == loadInfo.types[i] ||
                                asset.asset.GetType().IsSubclassOf(loadInfo.types[i])) {
                                asset.Retain();
                                obj = asset.asset;
                            }

                            loadInfo.onLoadeds[i](obj);
                        }

                        if (asset.Ref == 0) {
                            Unload(asset.path);
                        }
                    }
                    else {
                        foreach (var onLoaded in loadInfo.onLoadeds) {
                            onLoaded(null);
                        }
                    }

                    loadedAssets.Add(loadInfo.path);
                }
                else {
                    foreach (var onLoading in loadInfo.onLoadings) {
                        onLoading(loadInfo.request.progress);
                    }
                }
            }

            foreach (var loadedAsset in loadedAssets) {
                AssetAsyncLoadInfo loadInfo = loadingAssets[loadedAsset];
                loadingAssets.Remove(loadedAsset);
                PoolManager.Instance.ReleaseClass(loadInfo);
            }
            
#if UNITY_EDITOR
            System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder();
            stringBuilder.Append("[Resources Manager:SharedAssets] total: " + sharedAssets.Count + "\n");
            foreach (var asset in sharedAssets.Values) {
                stringBuilder.Append("asset: " + asset.path + "   ref: " + asset.Ref + "\n");
            }

            stringBuilder.Append("-------------------------------------------------\n");
            stringBuilder.Append("[Resources Manager:LoadingAssets] total: " + loadingAssets.Count + "\n");
            foreach (var loadInfo in loadingAssets.Values) {
                stringBuilder.Append("asset: " + loadInfo.path + "\n");
            }

            GameManager.Instance.resourceManagerContent = stringBuilder.ToString().TrimEnd('\n');
#endif

            yield return null;
        }
    }

    private Object LoadAsset(string path, Type type) {
        if (string.IsNullOrEmpty(path)) {
            throw new ArgumentNullException();
        }
        
        if (!sharedAssets.TryGetValue(path, out Asset asset)) {
            Object obj = assetLoader.LoadAsset(path, type);
            if (obj == null) {
                return null;
            }

            asset = PoolManager.Instance.GetClass<Asset>(path, obj);
            sharedAssets.Add(path, asset);
            assetIDMaps.Add(asset.asset.GetInstanceID(), asset);
        }

        asset.Retain();
        return asset.asset;
    }

    private void LoadAsset(string path, Type type, Callback<Object> onLoaded, Callback<float> onLoading) {
        if (string.IsNullOrEmpty(path) || type == null || onLoaded == null) {
            throw new ArgumentNullException();
        }

        if (sharedAssets.TryGetValue(path, out var asset)) {
            onLoading?.Invoke(1);
            Object obj = null;
            if (asset.asset.GetType() == type || asset.asset.GetType().IsSubclassOf(type)) {
                asset.Retain();
                obj = asset.asset;
            }

            onLoaded(obj);
            return;
        }

        if (waitingLoadAssets.TryGetValue(path, out var loadInfo)
            || loadingAssets.TryGetValue(path, out loadInfo)) {
            loadInfo.types.Add(type);
            loadInfo.onLoadeds.Add(onLoaded);
            if (onLoading != null) {
                loadInfo.onLoadings.Add(onLoading);
            }

            return;
        }

        loadInfo = PoolManager.Instance.GetClass<AssetAsyncLoadInfo>(path);
        loadInfo.types.Add(type);
        loadInfo.onLoadeds.Add(onLoaded);
        if (onLoading != null) {
            loadInfo.onLoadings.Add(onLoading);
        }

        waitingLoadAssets.Add(path, loadInfo);
    }

    public static Object Load(string path) {
        return Load<Object>(path);
    }

    public static T Load<T>(string path) where T : Object {
        return (T) Instance.LoadAsset(path, typeof(T));
    }

    public static void LoadAsync<T>(string path, Callback<Object> onLoaded, Callback<float> onLoading = null) where T : Object {
        Instance.LoadAsset(path, typeof(T), onLoaded, onLoading);
    }

    public override void Dispose() {
#if !UNITY_EDITOR
        GameManager.Instance.RemoveCoroutine(DoLoadAsync());
#endif
        assetLoader.Dispose();
        waitingLoadAssets.Clear();
        loadingAssets.Clear();
        sharedAssets.Clear();
        assetIDMaps.Clear();
        assetLoader = null;

        base.Dispose();
    }

    private void DoUnload(Asset asset) {
        if (asset.Release()) {
            assetLoader.UnloadAsset(asset);
            sharedAssets.Remove(asset.path);
            assetIDMaps.Remove(asset.asset.GetInstanceID());
            PoolManager.Instance.ReleaseClass(asset);
        }
    }

    public static void Unload(string path) {
        if (Instance.sharedAssets.TryGetValue(path, out var asset)) {
            Instance.DoUnload(asset);
        }

        if (Instance.waitingLoadAssets.TryGetValue(path, out var info)) {
            PoolManager.Instance.ReleaseClass(info);
            Instance.waitingLoadAssets.Remove(path);
        }

        if (Instance.loadingAssets.TryGetValue(path, out info)) {
            PoolManager.Instance.ReleaseClass(info);
        }
    }

    public static void Unload(Object obj) {
        if (obj == null) {
            return;
        }

        if (Instance.assetIDMaps.TryGetValue(obj.GetInstanceID(), out var asset)) {
            Instance.DoUnload(asset);
        }
    }

    public void UnloadUnusedAssets() {
        assetLoader.UnloadUnusedAssets();
    }
    
    private class AssetAsyncLoadInfo : ReusableClass {
        public string path { get; private set; }
        public AssetRequest request;
        public readonly List<Type> types = new List<Type>();
        public readonly List<Callback<float>> onLoadings = new List<Callback<float>>();
        public readonly List<Callback<Object>> onLoadeds = new List<Callback<Object>>();

        private AssetAsyncLoadInfo() {
            
        }

        protected override void OnSpawn(params object[] args) {
            path = (string)args[0];
            request = null;
            types.Clear();
            onLoadings.Clear();
            onLoadeds.Clear();
        }

        protected override void OnUnspawn() {
            if (request != null) {
                PoolManager.Instance.ReleaseClass(request);
                request = null;
            }
        }
    }
}