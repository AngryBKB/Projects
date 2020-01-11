using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public sealed class ResourcesManager : Manager<ResourcesManager> {
    private AssetLoader assetLoader;
    private readonly Dictionary<int, Asset> assetIDMaps = new Dictionary<int, Asset>();
    private readonly Dictionary<string, Asset> sharedAssets = new Dictionary<string, Asset>();
    private readonly Dictionary<string, AssetAsyncLoadInfo> loadingAssets = new Dictionary<string, AssetAsyncLoadInfo>();
    private readonly Dictionary<string, Asset> waitingDeleteAssets = new Dictionary<string, Asset>();

    private float time;

    private ResourcesManager() {
        
    }

    public override void Init() {
        time = 0;
#if UNITY_EDITOR
        assetLoader = GameManager.Instance.useAssetBundle ? (AssetLoader)new AssetBundleLoader() : new UnityResourcesLoader();
#else
        assetLoader = new AssetBundleLoader();
#endif
        coroutine = GameManager.Instance.AddCoroutine(Update());
        
#if UNITY_EDITOR
        coroutineContent = GameManager.Instance.AddCoroutine(UpdateContent());
#endif
    }

    private Coroutine coroutine;
    public IEnumerator Update() {
        while (true) {
            time += Time.deltaTime;
            if (time > 10f) {
                foreach (var asset in waitingDeleteAssets.Values) {
                    DoUnloadAsset(asset);
                }
                
                waitingDeleteAssets.Clear();
                time = 0;
            }
            
            yield return null;
        }
    }

#if UNITY_EDITOR
    private Coroutine coroutineContent;
    private System.Collections.IEnumerator UpdateContent() {
        while (true) {
            System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder();
            stringBuilder.Append("[Resources Manager:SharedAssets] total: " + sharedAssets.Count + "\n");
            foreach (var asset in sharedAssets.Values) {
                stringBuilder.Append("asset: " + asset.path + "   ref: " + asset.refCount + "\n");
            }

            stringBuilder.Append("-------------------------------------------------\n");
            stringBuilder.Append("[Resources Manager:LoadingAssets] total: " + loadingAssets.Count + "\n");
            foreach (var loadInfo in loadingAssets.Values) {
                stringBuilder.Append("asset: " + loadInfo.path + "\n");
            }

            stringBuilder.Append("-------------------------------------------------\n");
            stringBuilder.Append("[Resources Manager:WaitingDeleteAssets] total: " + waitingDeleteAssets.Count + "\n");
            foreach (var asset in waitingDeleteAssets.Values) {
                stringBuilder.Append("asset: " + asset.path + "\n");
            }
            
            GameManager.Instance.resourceManagerContent = stringBuilder.ToString().TrimEnd('\n');
            yield return null;
        }
    }
#endif

    private T Load<T>(string path) where T : Object{
        T obj;
        if (waitingDeleteAssets.TryGetValue(path, out var asset)) {
            obj = asset.asset as T;
            if (obj != null) {
                OnAssetLoaded(path, asset);
                waitingDeleteAssets.Remove(path);
            }
            else {
                Log.Warning($"[Resources Manager:Load<T>] asset already loaded, but type not match! type : {asset.asset.GetType()}-{typeof(T)} path: {path}");
            }

            return obj;
        }
        
        if (sharedAssets.TryGetValue(path, out asset)) {
            obj = asset.asset as T;
            if (obj != null) {
                asset.Retain();
            }
            else {
                Log.Warning($"[Resources Manager:Load<T>] asset already loaded, but type not match! type : {asset.asset.GetType()}-{typeof(T)} path: {path}");
            }

            return obj;
        }

        obj = assetLoader.LoadAsset<T>(path);
        if (obj != null) {
            OnAssetLoaded(path, obj);
        }

        return obj;
    }

    private void LoadAsync<T>(string path, Callback<Object> onLoaded) where T : Object {
        if (onLoaded == null) {
            throw new ArgumentNullException("[Resources Manager:LoadAsync<T>] callback for asset onloaded not allowed null!");
        }

        if (waitingDeleteAssets.TryGetValue(path, out var asset)) {
            T obj = asset.asset as T;
            if (obj != null) {
                OnAssetLoaded(path, asset);
                waitingDeleteAssets.Remove(path);
            }
            else {
                Log.Warning($"[Resources Manager:LoadAsync<T>] asset already loaded, but type not match! type : {asset.asset.GetType()}-{typeof(T)} path: {path}");
            }

            onLoaded(obj);
            return;
        }

        if (sharedAssets.TryGetValue(path, out asset)) {
            T obj = asset.asset as T;
            if (obj != null) {
                asset.Retain();
            }
            else {
                Log.Warning($"[Resources Manager:LoadAsync<T>] asset already loaded, but type not match! type : {asset.asset.GetType()}-{typeof(T)} path: {path}");
            }

            onLoaded(obj);
            return;
        }

        Type type = typeof(T);
        if (loadingAssets.TryGetValue(path, out var loadInfo)) {
            if (type.IsAssignableFrom(loadInfo.type)) {
                loadInfo.onLoadeds.Add(onLoaded);
            }
            else {
                Log.Warning($"[Resources Manager:LoadAsync<T>] asset are loading, but type not match! type : {loadInfo.type}-{type} path: {path}");
                onLoaded(null);
            }
            
            return;
        }

        var request = assetLoader.LoadAssetAsync(path, type);
        if (request == null) {
            onLoaded(null);
            return;
        }
        
        loadInfo = PoolManager.Instance.GetClass<AssetAsyncLoadInfo>(path, type);
        loadInfo.onLoadeds.Add(onLoaded);
        loadingAssets.Add(path, loadInfo);

        request.completed += obj => {
            if (obj != null) {
                asset = OnAssetLoaded(path, obj, loadInfo.onLoadeds.Count);
                foreach (var loaded in loadInfo.onLoadeds) {
                    loaded(obj);
                }

                if (asset.refCount == 0) {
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

    private Asset OnAssetLoaded(string path, Object obj, int reference = 1) {
        Asset asset = PoolManager.Instance.GetClass<Asset>(path, obj);
        OnAssetLoaded(path, asset, reference);

        return asset;
    }

    private void OnAssetLoaded(string path, Asset asset, int reference = 1) {
        asset.Retain(reference);
        assetIDMaps.Add(asset.id, asset);
        sharedAssets.Add(path, asset);
    }

    public static Object LoadAsset(string path) {
        return Instance.Load<Object>(path);
    }

    public static T LoadAsset<T>(string path) where T : Object {
        return Instance.Load<T>(path);
    }

    public static void LoadAssetAsync<T>(string path, Callback<Object> onLoaded) where T : Object {
        Instance.LoadAsync<T>(path, onLoaded);
    }

    public override void Dispose() {
        GameManager.Instance.RemoveCoroutine(coroutine);
        coroutine = null;
#if UNITY_EDITOR
        GameManager.Instance.RemoveCoroutine(coroutineContent);
        coroutineContent = null;
#endif
        assetLoader.Dispose();
        loadingAssets.Clear();
        sharedAssets.Clear();
        assetIDMaps.Clear();
        waitingDeleteAssets.Clear();
        assetLoader = null;

        base.Dispose();
    }

    private void DoUnloadAsset(Asset asset) {
        assetLoader.UnloadAsset(asset);
        PoolManager.Instance.ReleaseClass(asset);
    }

    private void UnloadAsset(Asset asset) {
        if (asset.Release()) {
            if (waitingDeleteAssets.TryGetValue(asset.path, out var temp)){
                Log.Warning("[Resources Manager:UnloadAsset] unload asset already exist in delete assets queue!");

                waitingDeleteAssets.Remove(temp.path);
                DoUnloadAsset(temp);
            }
            
            waitingDeleteAssets.Add(asset.path, asset);
            sharedAssets.Remove(asset.path);
            assetIDMaps.Remove(asset.id);
        }
    }

    private void UnloadAsset(string path) {
        if (path != null && sharedAssets.TryGetValue(path, out var asset)) {
            UnloadAsset(asset);
        }
    }

    private void UnloadAsset(Object obj) {
        if (obj != null && assetIDMaps.TryGetValue(obj.GetInstanceID(), out var asset)) {
            UnloadAsset(asset);
        }
    }

    public static void Unload(string path) {
        Instance.UnloadAsset(path);
    }

    public static void Unload(Object obj) {
        Instance.UnloadAsset(obj);
    }

    public static void UnloadUnusedAssets() {
        Instance.assetLoader.UnloadUnusedAssets();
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