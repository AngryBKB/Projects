using System;
using UnityEngine;
using System.Collections.Generic;
using Object = UnityEngine.Object;

public class ResourcesManager : Manager<ResourcesManager> {
    public AssetLoader assetLoader;
    public Callback<string> onLoadAssetFailed;
    public bool isLoadingAsset { get; private set; }
    private readonly Dictionary<string, Asset> sharedAssets = new Dictionary<string, Asset>();
    private readonly Queue<AssetInfo> waitingLoadAssets = new Queue<AssetInfo>();
    
    private ResourcesManager() {
        
    }

    public override void Init(Callback callback, params object[] args) {
        assetLoader = new AssetBundleLoader();
        onLoadAssetFailed = path => Debug.LogError("load asset failed! path: " + path);
        
        callback?.Invoke();
    }

    private Object LoadAsset(string path, Type type) {
        if (string.IsNullOrEmpty(path)) {
            throw new ArgumentNullException();
        }
        
        if (!sharedAssets.TryGetValue(path, out Asset asset)) {
            Object obj = assetLoader.LoadAsset(path, type);
            if (obj == null) {
                onLoadAssetFailed?.Invoke(path);
                return default;
            }

            asset = new Asset(obj, path);
            sharedAssets.Add(path, asset);
        }

        asset.Retain();
        return asset.asset;
    }

    private void LoadAsset(string path, Type type, Callback<Object> onLoaded) {
        if (string.IsNullOrEmpty(path) || onLoaded == null) {
            throw new ArgumentNullException();
        }
        
        waitingLoadAssets.Enqueue(new AssetInfo(path, type, onLoaded));
        DoLoadAsync();
    }

    private void DoLoadAsync() {
        if (isLoadingAsset || waitingLoadAssets.Count == 0) {
            return;
        }
        
        isLoadingAsset = true;
        var assetInfo = waitingLoadAssets.Dequeue();
        if (!sharedAssets.TryGetValue(assetInfo.path, out Asset asset)) {
            assetLoader.LoadAssetAsync(assetInfo.path, assetInfo.type, obj => {
                obj = (Object)Convert.ChangeType(obj, assetInfo.type);
                if (obj == null) {
                    onLoadAssetFailed?.Invoke(assetInfo.path);
                    return;
                }

                asset = new Asset(obj, assetInfo.path);
                sharedAssets.Add(assetInfo.path, asset);

                EndLoadAsync(asset, assetInfo.onLoaded);
            });
        }
        else {
            EndLoadAsync(asset, assetInfo.onLoaded);
        }
    }

    private void EndLoadAsync(Asset asset, Callback<Object> onLoaded) {
        asset.Retain();
        onLoaded.Invoke(asset.asset);
        isLoadingAsset = false;
        
        DoLoadAsync();
    }

    public static Object Load(string path) {
        return Load<Object>(path);
    }

    public static T Load<T>(string path) where T : Object {
        return (T) Instance.LoadAsset(path, typeof(T));
    }

    public static void Load(string path, Callback<Object> onLoaded) {
        Load<Object>(path, onLoaded);
    }

    public static void Load<T>(string path, Callback<Object> onLoaded) where T : Object {
        Instance.LoadAsset(path, typeof(T), onLoaded);
    }
    
    private class AssetInfo {
        public readonly string path;
        public readonly Type type;
        public readonly Callback<Object> onLoaded;

        public AssetInfo(string path, Type type, Callback<Object> onLoaded) {
            this.path = path;
            this.type = type;
            this.onLoaded = onLoaded;
        }
    }

    public override void Dispose() {
        waitingLoadAssets.Clear();
        sharedAssets.Clear();
        isLoadingAsset = false;
        assetLoader = null;
        onLoadAssetFailed = null;
        
        base.Dispose();
    }

    public void Unload(Asset asset) {
        if (asset.asset is GameObject) {
            assetLoader.UnloadUnusedAssets();
        }
        else {
            sharedAssets.Remove(asset.path);
            assetLoader.UnloadAsset(asset.asset);
        }
    }
}