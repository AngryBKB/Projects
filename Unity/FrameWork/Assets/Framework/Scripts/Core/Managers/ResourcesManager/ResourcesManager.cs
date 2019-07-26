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
                asset = PoolManager.Instance.GetClass<Asset>(path, obj);
                asset.Retain();
                sharedAssets.Add(path, asset);
                assetIDMaps.Add(asset.id, asset);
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

        Type type = typeof(T);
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

        if (loadingAssets.TryGetValue(path, out var _loadInfo)) {
            _loadInfo.types.Add(type);
            _loadInfo.onLoadeds.Add(onLoaded);
            return;
        }

        _loadInfo = PoolManager.Instance.GetClass<AssetAsyncLoadInfo>(path);
        _loadInfo.types.Add(type);
        _loadInfo.onLoadeds.Add(onLoaded);
        loadingAssets.Add(path, _loadInfo);
        
        var request = assetLoader.LoadAssetAsync<Object>(path);

        if (request == null) {
            onLoaded(null);
            loadingAssets.Remove(path);
            return;
        }

        request.completed += o => {
            var loadInfo = loadingAssets[path];
            if (o != null) {
                var _asset = PoolManager.Instance.GetClass<Asset>(path, request.asset);
                assetIDMaps.Add(_asset.id, _asset);
                sharedAssets.Add(loadInfo.path, _asset);
                for (int i = 0; i < loadInfo.types.Count; i++) {
                    Object obj = null;
                    if (_asset.asset.GetType() == loadInfo.types[i] ||
                        _asset.asset.GetType().IsSubclassOf(loadInfo.types[i])) {
                        _asset.Retain();
                        obj = _asset.asset;
                    }

                    loadInfo.onLoadeds[i](obj);
                }

                if (_asset.Ref == 0) {
                    UnloadAsset(_asset.path);
                }
            }
            else {
                foreach (var _onLoaded in loadInfo.onLoadeds) {
                    _onLoaded(null);
                }
            }

            loadingAssets.Remove(path);
            PoolManager.Instance.ReleaseClass(request);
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
        waitingLoadAssets.Clear();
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
        if (waitingLoadAssets.TryGetValue(path, out var info)) {
            PoolManager.Instance.ReleaseClass(info);
            waitingLoadAssets.Remove(path);
            return;
        }
        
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
        public AssetRequest request;
        public readonly List<Type> types = new List<Type>();
        public readonly List<Callback<Object>> onLoadeds = new List<Callback<Object>>();

        private AssetAsyncLoadInfo() {
            
        }

        protected override void OnSpawn(params object[] args) {
            path = (string)args[0];
            request = null;
            types.Clear();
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