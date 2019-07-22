using System;
using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using Object = UnityEngine.Object;

public sealed class ResourcesManager : Manager<ResourcesManager> {
    public AssetLoader assetLoader;
    private readonly Dictionary<int, Asset> assetIDMaps = new Dictionary<int, Asset>();
    private readonly Dictionary<string, Asset> sharedAssets = new Dictionary<string, Asset>();
    private readonly Dictionary<string, AssetInfo> waitingLoadAssets = new Dictionary<string, AssetInfo>();
    private readonly Dictionary<string, AssetInfo> loadingAssets = new Dictionary<string, AssetInfo>();
    
    private ResourcesManager() {
        
    }

    public override void Init(Callback callback, params object[] args) {
        assetLoader = new AssetBundleLoader();
        GameManager.Instance.AddCoroutine(DoLoadAsync());
        callback?.Invoke();
    }

    public IEnumerator DoLoadAsync() {
        while (true) {
            foreach (var assetInfo in waitingLoadAssets.Values) {
                assetInfo.request = assetLoader.LoadAssetAsync(assetInfo.path, typeof(Object));
                loadingAssets.Add(assetInfo.path, assetInfo);
            }
            
            waitingLoadAssets.Clear();

            List<string> loadedAssets = new List<string>();
            foreach (var assetInfo in loadingAssets.Values) {
                if (assetInfo.request.isDone) {
                    if (assetInfo.request.asset != null) {
                        Asset asset = PoolManager.Instance.GetClass<Asset>(assetInfo.path, assetInfo.request.asset);
                        assetIDMaps.Add(asset.asset.GetInstanceID(), asset);
                        sharedAssets.Add(assetInfo.path, asset);
                        for (int i = 0; i < assetInfo.types.Count; i++) {
                            Object obj = null;
                            if (asset.asset.GetType() == assetInfo.types[i] ||
                                asset.asset.GetType().IsSubclassOf(assetInfo.types[i])) {
                                asset.Retain();
                                obj = asset.asset;
                            }

                            assetInfo.onLoadeds[i](obj);
                        }

                        if (asset.Count == 0) {
                            Unload(asset.path);
                        }
                    }
                    else {
                        foreach (var onLoaded in assetInfo.onLoadeds) {
                            onLoaded(null);
                        }
                    }

                    loadedAssets.Add(assetInfo.path);
                }
                else {
                    foreach (var onLoading in assetInfo.onLoadings) {
                        onLoading(assetInfo.request.progress);
                    }
                }
            }

            foreach (var loadedAsset in loadedAssets) {
                AssetInfo assetInfo = loadingAssets[loadedAsset];
                loadingAssets.Remove(loadedAsset);
                PoolManager.Instance.ReleaseClass(assetInfo);
            }
            
#if UNITY_EDITOR
            if (Input.GetKey(KeyCode.F1) == false) {
                System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder();
                stringBuilder.Append("[ResourcesManager:SharedAssets] total: " + sharedAssets.Count + "\n");
                foreach (var asset in sharedAssets.Values) {
                    stringBuilder.Append("asset: " + asset.path + "   count: " + asset.Count + "\n");
                }

                stringBuilder.Append("----------------------------------------------\n");
                stringBuilder.Append("[ResourcesManager:LoadingAssets] total: " + loadingAssets.Count + "\n");
                foreach (var asset in loadingAssets.Values) {
                    stringBuilder.Append("asset: " + asset.path + "\n");
                }

                GameManager.Instance.resourceManagerContent = new System.Text.RegularExpressions.Regex(@"[\s\S]*(?=\n)$").Match(stringBuilder.ToString()).Value;
            }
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

        if (waitingLoadAssets.TryGetValue(path, out var assetInfo)
            || loadingAssets.TryGetValue(path, out assetInfo)) {
            assetInfo.types.Add(type);
            assetInfo.onLoadeds.Add(onLoaded);
            if (onLoading != null) {
                assetInfo.onLoadings.Add(onLoading);
            }

            return;
        }

        assetInfo = PoolManager.Instance.GetClass<AssetInfo>(path);
        assetInfo.types.Add(type);
        assetInfo.onLoadeds.Add(onLoaded);
        if (onLoading != null) {
            assetInfo.onLoadings.Add(onLoading);
        }

        waitingLoadAssets.Add(path, assetInfo);
        //DoLoadAsync();
    }

//    private void DoLoadAsync() {
//        if (isLoadingAsset || waitingLoadAssets.Count == 0) {
//            return;
//        }
//        
//        isLoadingAsset = true;
//        var assetInfo = waitingLoadAssets.Dequeue();
//        if (!sharedAssets.TryGetValue(assetInfo.path, out Asset asset)) {
//            assetLoader.LoadAssetAsync(assetInfo.path, assetInfo.type, obj => {
//                obj = (Object)Convert.ChangeType(obj, assetInfo.type);
//                if (obj == null) {
//                    onLoadAssetFailed?.Invoke(assetInfo.path);
//                    return;
//                }
//
//                asset = new Asset(obj, assetInfo.path);
//                sharedAssets.Add(assetInfo.path, asset);
//
//                EndLoadAsync(asset, assetInfo.onLoaded);
//            });
//        }
//        else {
//            EndLoadAsync(asset, assetInfo.onLoaded);
//        }
//    }

//    private void EndLoadAsync(Asset asset, Callback<Object> onLoaded) {
//        asset.Retain();
//        onLoaded.Invoke(asset.asset);
//        isLoadingAsset = false;
//        
//        DoLoadAsync();
//    }

    public static Object Load(string path) {
        return Load<Object>(path);
    }

    public static T Load<T>(string path) where T : Object {
        return (T) Instance.LoadAsset(path, typeof(T));
    }

    public static void Load<T>(string path, Callback<Object> onLoaded, Callback<float> onLoading = null) where T : Object {
        Instance.LoadAsset(path, typeof(T), onLoaded, onLoading);
    }

//    public static void Load<T>(string path, Callback<Object> onLoaded, Callback<float> onLoading = null) where T : Object {
//        Instance.LoadAsset(path, typeof(T), onLoaded, onLoading);
//    }
    
    private class AssetInfo : ReusableClass {
        public string path { get; private set; }
        public AssetRequest request;
        public readonly List<Type> types = new List<Type>();
        public readonly List<Callback<float>> onLoadings = new List<Callback<float>>();
        public readonly List<Callback<Object>> onLoadeds = new List<Callback<Object>>();

        private AssetInfo() {
            
        }

        protected override void OnSpawn(params object[] args) {
            path = args[0] as string;
            request = null;
            types.Clear();
            onLoadings.Clear();
            onLoadeds.Clear();
        }

        protected override void OnUnspawn() {
            PoolManager.Instance.ReleaseClass(request);
        }
    }

    public override void Dispose() {
        GameManager.Instance.RemoveCoroutine(DoLoadAsync());
        assetLoader.Dispose();
        waitingLoadAssets.Clear();
        loadingAssets.Clear();
        sharedAssets.Clear();
        assetIDMaps.Clear();
        assetLoader = null;

        base.Dispose();
    }

    private void DoUnload(Asset asset) {
        assetLoader.UnloadAsset(asset);
        sharedAssets.Remove(asset.path);
        assetIDMaps.Remove(asset.asset.GetInstanceID());
        PoolManager.Instance.ReleaseClass(asset);
    }

    public void Unload(string path) {
        if (sharedAssets.TryGetValue(path, out var asset)) {
            if (asset.Release()) {
                DoUnload(asset);
            }
        }
    }

    public void Unload(Object obj) {
        if (obj == null) {
            return;
        }

        if (assetIDMaps.TryGetValue(obj.GetInstanceID(), out var asset)) {
            if (asset.Release()) {
                DoUnload(asset);
            }
        }
    }

    public void UnloadUnusedAssets() {
        assetLoader.UnloadUnusedAssets();
    }
}