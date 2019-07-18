using System;
using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using Object = UnityEngine.Object;

public class ResourcesManager : Manager<ResourcesManager> {
    public AssetLoader assetLoader;
    public Callback<string> onLoadAssetFailed;
    //public bool isLoadingAsset { get; private set; }
    private readonly Dictionary<string, Asset> sharedAssets = new Dictionary<string, Asset>();
    private readonly Dictionary<string, AssetInfo> waitingLoadAssets = new Dictionary<string, AssetInfo>();
    private readonly List<AssetInfo> loadingAssets = new List<AssetInfo>();
    
    private ResourcesManager() {
        
    }

    public override void Init(Callback callback, params object[] args) {
        assetLoader = new AssetBundleLoader();
        onLoadAssetFailed = path => Debug.LogError("load asset failed! path: " + path);

        GameManager.Instance.AddCoroutine(DoLoadAsync());
        callback?.Invoke();
    }

    public IEnumerator DoLoadAsync() {
        while (true) {
            if (waitingLoadAssets.Count != 0) {
                foreach (var assetInfo in waitingLoadAssets.Values) {
                    assetInfo.request = assetLoader.LoadAssetAsync(assetInfo.path);
                    loadingAssets.Add(assetInfo);
                }
                
                waitingLoadAssets.Clear();
            }

            if (loadingAssets.Count != 0) {
                for (int i = loadingAssets.Count - 1; i >= 0; i--) {
                    var assetInfo = loadingAssets[i];
                    if (assetInfo.request.isDone) {
                        Asset asset = new Asset(assetInfo.request.asset, assetInfo.path);
                        sharedAssets.Add(assetInfo.path, asset);
                        foreach (var onLoaded in assetInfo.onLoaded) {
                            onLoaded(asset.asset);
                        }

                        loadingAssets.RemoveAt(i);
                        PoolManager.Instance.Release(assetInfo);
                    }
                    else {
                        foreach (var onLoading in assetInfo.onLoading) {
                            onLoading?.Invoke(assetInfo.request.progress);
                        }
                    }
                }
            }

            yield return null;
        }
    }

    private Object LoadAsset(string path, Type type) {
        if (string.IsNullOrEmpty(path)) {
            throw new ArgumentNullException();
        }
        
        if (!sharedAssets.TryGetValue(path, out Asset asset)) {
            Object obj = assetLoader.LoadAsset(path, type);
            if (Convert.ChangeType(obj, type) == null) {
                onLoadAssetFailed?.Invoke(path);
                return default;
            }

            asset = new Asset(obj, path);
            sharedAssets.Add(path, asset);
        }

        asset.Retain();
        return asset.asset;
    }

    private void LoadAsset(string path, Callback<Object> onLoaded, Callback<float> onLoading) {
        if (string.IsNullOrEmpty(path) || onLoaded == null) {
            throw new ArgumentNullException();
        }

        if (sharedAssets.TryGetValue(path, out var asset)) {
            onLoading?.Invoke(1);
            onLoaded(asset.asset);
            return;
        }

        if (waitingLoadAssets.TryGetValue(path, out var assetInfo)) {
            assetInfo.onLoaded.Add(onLoaded);
            return;
        }

        assetInfo = PoolManager.Instance.Get<AssetInfo>();
        assetInfo.path = path;
        assetInfo.onLoaded.Add(onLoaded);
        if (onLoading != null) {
            assetInfo.onLoading.Add(onLoading);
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

    public static void Load(string path, Callback<Object> onLoaded, Callback<float> onLoading = null) {
        Instance.LoadAsset(path, onLoaded, onLoading);
    }

//    public static void Load<T>(string path, Callback<Object> onLoaded, Callback<float> onLoading = null) where T : Object {
//        Instance.LoadAsset(path, typeof(T), onLoaded, onLoading);
//    }
    
    private class AssetInfo : ReusableClass {
        public string path;
        public AssetRequest request;
        public readonly List<Callback<float>> onLoading = new List<Callback<float>>();
        public readonly List<Callback<Object>> onLoaded = new List<Callback<Object>>();

        protected override void OnUnspawn() {
            PoolManager.Instance.Release(request);
            
            path = "";
            request = null;
            onLoading.Clear();
            onLoaded.Clear();
        }
    }

    public override void Dispose() {
        waitingLoadAssets.Clear();
        sharedAssets.Clear();
        //isLoadingAsset = false;
        assetLoader = null;
        onLoadAssetFailed = null;
        
        base.Dispose();
    }

    public void Unload(Asset asset) {
        assetLoader.UnloadAsset(asset, false);
    }
}