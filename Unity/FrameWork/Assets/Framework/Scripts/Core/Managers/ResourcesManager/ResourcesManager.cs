using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.Core {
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
            if (!assetLoader.CheckAssetType(path, typeof(T))) {
                return null;
            }
        
            T obj;
            if (waitingDeleteAssets.TryGetValue(path, out var asset)) {
                obj = asset.asset as T;
                OnAssetLoaded(path, asset);
                waitingDeleteAssets.Remove(path);
                return obj;
            }
        
            if (sharedAssets.TryGetValue(path, out asset)) {
                obj = asset.asset as T;
                asset.Retain();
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
                Log.Error("[Resources Manager:LoadAsync<T>] callback for asset onloaded not allowed null!");
                return;
            }

            Type type = typeof(T);
            if (!assetLoader.CheckAssetType(path, type)) {
                onLoaded(null);
                return;
            }

            if (waitingDeleteAssets.TryGetValue(path, out var asset)) {
                OnAssetLoaded(path, asset);
                waitingDeleteAssets.Remove(path);
                onLoaded(asset.asset as T);
                return;
            }

            if (sharedAssets.TryGetValue(path, out asset)) {
                asset.Retain();
                onLoaded(asset.asset as T);
                return;
            }

            if (loadingAssets.TryGetValue(path, out var loadInfo)) {
                loadInfo.onLoadeds.Add(onLoaded);
                return;
            }

            var request = assetLoader.LoadAssetAsync<T>(path);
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
                        try {
                            loaded(obj);
                        }
                        catch {
                            // ignored
                        }
                    }
                }
                else {
                    foreach (var loaded in loadInfo.onLoadeds) {
                        try {
                            loaded(null);
                        }
                        catch {
                            // ignored
                        }
                    }
                }

                loadingAssets.Remove(path);
                PoolManager.Instance.ReleaseClass(request);
                PoolManager.Instance.ReleaseClass(loadInfo);
            
            };
        }

        private Asset OnAssetLoaded(string path, Object obj, int refCount = 1) {
            Asset asset = PoolManager.Instance.GetClass<Asset>(path, obj);
            OnAssetLoaded(path, asset, refCount);
            return asset;
        }

        private void OnAssetLoaded(string path, Asset asset, int refCount = 1) {
            asset.Retain(refCount);
            assetIDMaps.Add(asset.id, asset);
            sharedAssets.Add(path, asset);
        }

        // public static Object LoadAsset(string path) {
        //     return Instance.Load<Object>(path);
        // }
        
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
            if (loadingAssets.TryGetValue(path, out var loadInfo)) {
                assetLoader.UnloadAsset(path);
                loadingAssets.Remove(path);
                PoolManager.Instance.ReleaseClass(loadInfo);
            }
            else if (sharedAssets.TryGetValue(path, out var asset)) {
                UnloadAsset(asset);
            }
            else {
                Debug.LogError($"[Resources Manager:UnloadAsset] Object({path}) not load from ResourcesManager!");
            }
        }

        private void UnloadAsset(Object obj) {
            if (assetIDMaps.TryGetValue(obj.GetHashCode(), out var asset)) {
                UnloadAsset(asset);
            }
            else {
                Debug.LogError($"[Resources Manager:UnloadAsset] Object({obj.name}) not load from ResourcesManager!");
            }
        }

        public static T LoadAsset<T>(string path) where T : Object {
            return Instance.Load<T>(path);
        }

        public static Sprite LoadSprite(string atlasPath, string spriteName) {
            return null;
        }

        public static void LoadAssetAsync<T>(string path, Callback<Object> onLoaded) where T : Object {
            Instance.LoadAsync<T>(path, onLoaded);
        }

        public static void LoadSpriteAsync(string atlasManager, string spriteName, Callback<Sprite> onLoaded) {
            
        }

        public static void Unload(string path) {
            if (!string.IsNullOrEmpty(path)) {
                Instance.UnloadAsset(path);
            }
        }

        public static void Unload(Object obj) {
            if (obj != null) {
                Instance.UnloadAsset(obj);
            }
        }

        public static void UnloadUnusedAssets() {
            Instance.assetLoader.UnloadUnusedAssets();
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

    }
}