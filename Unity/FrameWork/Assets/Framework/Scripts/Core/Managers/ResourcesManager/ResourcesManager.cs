using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public sealed class ResourcesManager : Manager<ResourcesManager> {
    public AssetLoader assetLoader;
    private readonly Dictionary<int, Asset> assetIDMaps = new Dictionary<int, Asset>();
    private readonly Dictionary<string, Asset> sharedAssets = new Dictionary<string, Asset>();
    private readonly Dictionary<string, AssetAsyncLoadInfo> loadingAssets = new Dictionary<string, AssetAsyncLoadInfo>();
    private readonly Dictionary<string, Asset> waitingDeleteAssets = new Dictionary<string, Asset>();

    private float time;
        
    private ResourcesManager() {
        
    }

    public override void Init(Callback callback, params object[] args) {
        time = 0;
        assetLoader = new AssetBundleLoader();
        GameManager.Instance.AddCoroutine(DoLoadAsync());
        callback?.Invoke();
    }

    public IEnumerator DoLoadAsync() {
        while (true) {
//            foreach (var loadInfo in waitingLoadAssets.Values) {
//                loadInfo.request = assetLoader.LoadAssetAsync<Object>(loadInfo.path);
//                loadingAssets.Add(loadInfo.path, loadInfo);
//            }
//            
//            waitingLoadAssets.Clear();

//            List<string> loadedAssets = new List<string>();
//            foreach (var loadInfo in loadingAssets.Values) {
//                if (loadInfo.request.isDone) {
//                    if (loadInfo.request.asset != null) {
//                        Asset asset = PoolManager.Instance.GetClass<Asset>(loadInfo.path, loadInfo.request.asset);
//                        assetIDMaps.Add(asset.id, asset);
//                        sharedAssets.Add(loadInfo.path, asset);
//                        for (int i = 0; i < loadInfo.types.Count; i++) {
//                            Object obj = null;
//                            if (asset.asset.GetType() == loadInfo.types[i] || asset.asset.GetType().IsSubclassOf(loadInfo.types[i])) {
//                                asset.Retain();
//                                obj = asset.asset;
//                            }
//
//                            loadInfo.onLoadeds[i](obj);
//                        }
//
//                        if (asset.Ref == 0) {
//                            UnloadAsset(asset.path);
//                        }
//                    }
//                    else {
//                        foreach (var onLoaded in loadInfo.onLoadeds) {
//                            onLoaded(null);
//                        }
//                    }
//
//                    loadedAssets.Add(loadInfo.path);
//                }
//            }
//
//            foreach (var loadedAsset in loadedAssets) {
//                AssetAsyncLoadInfo loadInfo = loadingAssets[loadedAsset];
//                loadingAssets.Remove(loadedAsset);
//                PoolManager.Instance.ReleaseClass(loadInfo);
//            }

            time += Time.deltaTime;
            if (time > 10) {
                foreach (var asset in waitingDeleteAssets.Values) {
                    DoUnloadAsset(asset);
                }
                
                waitingDeleteAssets.Clear();
                time = 0;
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

            stringBuilder.Append("-------------------------------------------------\n");
            stringBuilder.Append("[Resources Manager:WaitingDeleteAssets] total: " + waitingDeleteAssets.Count + "   time: " + (10 - time).ToString("0") + "\n");
            foreach (var asset in waitingDeleteAssets.Values) {
                stringBuilder.Append("asset: " + asset.path + "\n");
            }
            
            GameManager.Instance.resourceManagerContent = stringBuilder.ToString().TrimEnd('\n');
#endif

            yield return null;
        }
    }

    private T Load<T>(string path) where T : Object{
        if (string.IsNullOrEmpty(path)) {
            throw new ArgumentNullException();
        }

        T obj;
        if (waitingDeleteAssets.TryGetValue(path, out var asset)) {
            obj = (T) asset.asset;
            if (obj != null) {
                asset.Retain();
                sharedAssets.Add(path, asset);
                assetIDMaps.Add(asset.id, asset);
                waitingDeleteAssets.Remove(path);
                return obj;
            }
        }
        
        if (sharedAssets.TryGetValue(path, out asset)) {
            obj = (T) asset.asset;
            if (obj != null) {
                asset.Retain();
                return obj;
            }
        }

        obj = assetLoader.LoadAsset<T>(path);
        if (obj != null) {
            asset = PoolManager.Instance.GetClass<Asset>(path, obj);
            asset.Retain();
            sharedAssets.Add(path, asset);
            assetIDMaps.Add(asset.id, asset);
        }

        return obj;
    }

    private void LoadAsync<T>(string path, Callback<Object> onLoaded) where T : Object {
        if (string.IsNullOrEmpty(path) || onLoaded == null) {
            throw new ArgumentNullException();
        }

        if (waitingDeleteAssets.TryGetValue(path, out var asset)) {
            T obj = (T) asset.asset;
            if (obj != null) {
                asset.Retain();
                sharedAssets.Add(path, asset);
                assetIDMaps.Add(asset.id, asset);
                waitingDeleteAssets.Remove(path);
                onLoaded(obj);
                return;
            }
        }

        if (sharedAssets.TryGetValue(path, out asset)) {
            T obj = (T) asset.asset;
            if (obj != null) {
                asset.Retain();
                onLoaded(obj);
                return;
            }
        }

        Type type = typeof(T);
        if (loadingAssets.TryGetValue(path, out var loadInfo) && (loadInfo.type == type || loadInfo.type.IsSubclassOf(type))) {
            loadInfo.onLoadeds.Add(onLoaded);
            return;
        }

        loadInfo = PoolManager.Instance.GetClass<AssetAsyncLoadInfo>(path, type);
        loadInfo.onLoadeds.Add(onLoaded);
        loadingAssets.Add(path, loadInfo);
        
        var request = assetLoader.LoadAssetAsync<T>(path);

        if (request == null) {
            onLoaded(null);
            loadingAssets.Remove(path);
            return;
        }

        request.completed += o => {
            if (o != null) {
                asset = PoolManager.Instance.GetClass<Asset>(path, request.asset);
                assetIDMaps.Add(asset.id, asset);
                sharedAssets.Add(path, asset);
                foreach (var loaded in loadInfo.onLoadeds) {
                    asset.Retain();
                    loaded(o);
                }

                if (asset.Ref == 0) {
                    UnloadAsset(path);
                }
            }
            else {
                foreach (var loaded in loadInfo.onLoadeds) {
                    loaded(null);
                }
            }

            loadingAssets.Remove(path);
            PoolManager.Instance.ReleaseClass(request);
            PoolManager.Instance.ReleaseClass(loadInfo);
        };
    }

    private void OnAssetLoaded(Object obj) {
        
    }

    public static Object LoadAsset(string path) {
        return LoadAsset<Object>(path);
    }

    public static T LoadAsset<T>(string path) where T : Object {
        return Instance.Load<T>(path);
    }

    public static void LoadAssetAsync<T>(string path, Callback<Object> onLoaded) where T : Object {
        Instance.LoadAsync<T>(path, onLoaded);
    }

    public override void Dispose() {
#if !UNITY_EDITOR
        GameManager.Instance.RemoveCoroutine(DoLoadAsync());
#endif
        assetLoader.Dispose();
        loadingAssets.Clear();
        sharedAssets.Clear();
        assetIDMaps.Clear();
        assetLoader = null;

        base.Dispose();
    }

    private void DoUnloadAsset(Asset asset) {
        assetLoader.UnloadAsset(asset);
        PoolManager.Instance.ReleaseClass(asset);
    }

    private void UnloadAsset(Asset asset) {
        if (asset.Release()) {
            waitingDeleteAssets.Add(asset.path, asset);

            sharedAssets.Remove(asset.path);
            assetIDMaps.Remove(asset.id);
        }
    }

    private void UnloadAsset(string path) {
        if (sharedAssets.TryGetValue(path, out var asset)) {
            UnloadAsset(asset);
        }
    }

    private void UnloadAsset(Object obj) {
        if (obj == null) {
            return;
        }
        
        if (assetIDMaps.TryGetValue(obj.GetInstanceID(), out var asset)) {
            UnloadAsset(asset);
        }
    }

    public static void Unload(string path) {
        Instance.UnloadAsset(path);
    }

    public static void Unload(Object obj) {
        Instance.UnloadAsset(obj);
    }

    public void UnloadUnusedAssets() {
        assetLoader.UnloadUnusedAssets();
    }
    
    private class AssetAsyncLoadInfo : ReusableClass {
        public string path { get; private set; }
        
        public Type type { get; private set; }
        
        public readonly List<Callback<Object>> onLoadeds = new List<Callback<Object>>();

        private AssetAsyncLoadInfo() {
            
        }

        protected override void OnSpawn(params object[] args) {
            path = (string) args[0];
            type = (Type) args[1];
        }

        protected override void OnUnspawn() {
            path = "";
            type = null;
            onLoadeds.Clear();
        }
    }
}