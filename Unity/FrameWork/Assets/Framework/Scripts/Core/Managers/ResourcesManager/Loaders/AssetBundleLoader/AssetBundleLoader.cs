using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.Core {
    internal class AssetBundleLoader : AssetLoader {
        private AssetBundleManifest manifest;
        private static string assetBundleRootPath;

        private readonly Dictionary<string, AssetBundleRecorder> recorders = new Dictionary<string, AssetBundleRecorder>();
        private readonly Dictionary<string, AssetBundleFile> loadedFiles = new Dictionary<string, AssetBundleFile>();
        private readonly Dictionary<string, AssetBundleFile> loadingFiles = new Dictionary<string, AssetBundleFile>();
        private readonly Dictionary<int, Asset> assetIdMaps = new Dictionary<int, Asset>();
        private readonly Dictionary<string, Dictionary<string, List<AssetAsyncLoadInfo>>> loadAsyncInfos = new Dictionary<string, Dictionary<string, List<AssetAsyncLoadInfo>>>();

        public override void Init() {
            assetBundleRootPath = PathUtility.AssetBundleRootPath;

            var assetBundle = AssetBundle.LoadFromFile(PathUtility.AssetBundleManifestAssetBundleName);
            manifest = assetBundle.LoadAsset<AssetBundleManifest>("AssetBundleManifest");

            assetBundle = AssetBundle.LoadFromFile(GetAssetBundlePath(PathUtility.AssetBundleRecorderAssetBundleName));
            var configBytes = assetBundle.LoadAsset<TextAsset>(PathUtility.AssetBundleRecorderAssetName).bytes;
            var buffer = new BinaryBuffer(configBytes);
            while (buffer.CanRead()) {
                var recorder = new AssetBundleRecorder {
                    path = buffer.ReadString(),
                    assetName = buffer.ReadString(),
                    assetBundleName = buffer.ReadString(),
                };

                recorders.Add(recorder.path, recorder);
            }

            assetBundle.Unload(true);

            loadAsyncInfos.Add("AssetAsync", new Dictionary<string, List<AssetAsyncLoadInfo>>());
            loadAsyncInfos.Add("SubAssetAsync", new Dictionary<string, List<AssetAsyncLoadInfo>>());
            loadAsyncInfos.Add("WithSubAssetsAsync", new Dictionary<string, List<AssetAsyncLoadInfo>>());

            AssetBundleFile.onLoadedAssetAsync = OnLoadedAssetAsync;
            AssetBundleFile.onLoadedSubAssetAsync = OnLoadedSubAssetAsync;
            AssetBundleFile.onLoadedWithSubAssetsAsync = OnLoadedWithSubAssetsAsync;
        }

        private readonly List<AssetBundleFile> temps = new List<AssetBundleFile>();

        public override void Update() {
            foreach (var file in loadingFiles.Values) {
                if (file.isDone) {
                    temps.Add(file);
                }
            }

            foreach (var temp in temps) {
                loadingFiles.Remove(temp.assetBundleName);
                loadedFiles.Add(temp.assetBundleName, temp);
                
                temp.AllAssetsLoaded();
            }

            temps.Clear();
        }

        public override T LoadAsset<T>(string path) {
            if (!recorders.TryGetValue(path, out var recorder)) {
                return null;
            }

            var file = FindOrCreateAssetBundleFile(recorder.assetBundleName, LoadType.Sync);
            var asset = file.LoadAsset(recorder.assetName);
            if (asset == null || !(asset.asset is T result)) {
                return null;
            }

            asset.Retain();
            assetIdMaps[asset.id] = asset;
            return result;
        }

        public override void LoadAssetAsync<T>(string path, Callback<Object> onLoadedAsset) {
            if (onLoadedAsset == null) {
                return;
            }

            if (!recorders.TryGetValue(path, out var recorder)) {
                onLoadedAsset.SafeInvoke(null);
                return;
            }

            var assetAsyncInfos = loadAsyncInfos["AssetAsync"];

            var assetName = recorder.assetName;
            if (!assetAsyncInfos.TryGetValue(assetName, out var asyncInfos)) {
                asyncInfos = new List<AssetAsyncLoadInfo>();
                assetAsyncInfos.Add(assetName, asyncInfos);
            }
            
            asyncInfos.Add(PoolManager.Instance.GetClass<AssetAsyncLoadInfo>(typeof(T), onLoadedAsset, null));

            var file = FindOrCreateAssetBundleFile(recorder.assetBundleName, LoadType.Async);
            file.LoadAssetAsync(assetName);
        }

        public override T LoadSubAsset<T>(string path, string subAssetName) {
            if (!recorders.TryGetValue(path, out var recorder)) {
                return null;
            }

            var file = FindOrCreateAssetBundleFile(recorder.assetBundleName, LoadType.Sync);
            var asset = file.LoadSubAsset(recorder.assetName, subAssetName);
            if (asset == null || !(asset.asset is T result)) {
                return null;
            }

            asset.Retain();
            assetIdMaps[asset.id] = asset;
            return result;
        }
        
        public override void LoadSubAssetAsync<T>(string path, string subAssetName, Callback<Object> onLoadedSubAsset) {
            if (onLoadedSubAsset == null) {
                return;
            }

            if (!recorders.TryGetValue(path, out var recorder)) {
                onLoadedSubAsset.SafeInvoke(null);
                return;
            }

            var assetAsyncInfos = loadAsyncInfos["SubAssetAsync"];
            
            if (!assetAsyncInfos.TryGetValue(recorder.assetName + subAssetName, out var asyncInfos)) {
                asyncInfos = new List<AssetAsyncLoadInfo>();
                assetAsyncInfos.Add(recorder.assetName + subAssetName, asyncInfos);
            }

            asyncInfos.Add(PoolManager.Instance.GetClass<AssetAsyncLoadInfo>(typeof(T), onLoadedSubAsset, null));

            var file = FindOrCreateAssetBundleFile(recorder.assetBundleName, LoadType.Async);
            file.LoadSubAssetAsync(recorder.assetName, subAssetName);
        }

        public override T[] LoadWithSubAssets<T>(string path) {
            if (!recorders.TryGetValue(path, out var recorder)) {
                return null;
            }

            var file = FindOrCreateAssetBundleFile(recorder.assetBundleName, LoadType.Sync);
            var assets = file.LoadWithSubAssets(recorder.assetName);
            if (assets == null) {
                return null;
            }

            List<T> results = new List<T>();
            foreach (var asset in assets) {
                if (!(asset.asset is T result)) {
                    continue;
                }

                results.Add(result);
                assetIdMaps[asset.id] = asset;
                asset.Retain();
            }

            return results.ToArray();
        }

        public override void LoadWithSubAssetsAsync<T>(string path, Callback<Object[]> onLoadedWithSubAssets) {
            if (onLoadedWithSubAssets == null) {
                return;
            }

            if (!recorders.TryGetValue(path, out var recorder)) {
                onLoadedWithSubAssets.SafeInvoke(null);
                return;
            }

            var withSubAssetsAsyncInfos = loadAsyncInfos["WithSubAssetsAsync"];

            var assetName = recorder.assetName;
            if (!withSubAssetsAsyncInfos.TryGetValue(assetName, out var asyncInfos)) {
                asyncInfos = new List<AssetAsyncLoadInfo>();
                withSubAssetsAsyncInfos.Add(assetName, asyncInfos);
            }

            asyncInfos.Add(PoolManager.Instance.GetClass<AssetAsyncLoadInfo>(typeof(T), null, onLoadedWithSubAssets));

            var file = FindOrCreateAssetBundleFile(recorder.assetBundleName, LoadType.Async);
            file.LoadWithSubAssetsAsync(assetName);
        }

        private void OnLoadedAssetAsync(string assetName, Asset asset) {
            var assetAsyncInfos = loadAsyncInfos["AssetAsync"];
            if (!assetAsyncInfos.TryGetValue(assetName, out var asyncInfos)) {
                return;
            }

            if (asset != null) {
                foreach (var info in asyncInfos) {
                    Object result = null;
                    if (info.type.IsInstanceOfType(asset.asset)) {
                        asset.Retain();
                        assetIdMaps[asset.id] = asset;
                        result = asset.asset;
                    }

                    info.onLoadedAsset.SafeInvoke(result);
                    PoolManager.Instance.ReleaseClass(info);
                }
            }
            else {
                foreach (var info in asyncInfos) {
                    info.onLoadedAsset.SafeInvoke(null);
                    PoolManager.Instance.ReleaseClass(info);
                }
            }

            assetAsyncInfos.Remove(assetName);
        }

        private void OnLoadedSubAssetAsync(string assetName, string subAssetName, Asset asset) {
            var subAssetAsyncInfo = loadAsyncInfos["SubAssetAsync"];
            if (!subAssetAsyncInfo.TryGetValue(assetName + subAssetName, out var asyncInfos)) {
                return;
            }

            if (asset != null) {
                foreach (var info in asyncInfos) {
                    Object result = null;
                    if (info.type.IsInstanceOfType(asset.asset)) {
                        asset.Retain();
                        assetIdMaps[asset.id] = asset;
                        result = asset.asset;
                    }

                    info.onLoadedAsset.SafeInvoke(result);
                    PoolManager.Instance.ReleaseClass(info);
                }
            }
            else {
                foreach (var info in asyncInfos) {
                    info.onLoadedAsset.SafeInvoke(null);
                    PoolManager.Instance.ReleaseClass(info);
                }
            }

            subAssetAsyncInfo.Remove(assetName);
        }

        private void OnLoadedWithSubAssetsAsync(string assetName, Asset[] assets) {
            var withSubAssetsAsyncInfos = loadAsyncInfos["WithSubAssetsAsync"];
            if (!withSubAssetsAsyncInfos.TryGetValue(assetName, out var asyncInfos)) {
                return;
            }

            if (assets != null) {
                foreach (var info in asyncInfos) {
                    List<Object> results = new List<Object>();
                    foreach (var asset in assets) {
                        if (!info.type.IsInstanceOfType(asset.asset)) {
                            continue;
                        }

                        asset.Retain();
                        assetIdMaps[asset.id] = asset;
                        results.Add(asset.asset);
                    }

                    info.onLoadedWithSubAssets.SafeInvoke(results.ToArray());
                    PoolManager.Instance.ReleaseClass(info);
                }
            }
            else {
                foreach (var info in asyncInfos) {
                    info.onLoadedWithSubAssets.SafeInvoke(null);
                    PoolManager.Instance.ReleaseClass(info);
                }
            }

            withSubAssetsAsyncInfos.Remove(assetName);
        }

        public override void UnloadAsset(Object obj) {
            if (obj != null && assetIdMaps.TryGetValue(obj.GetHashCode(), out var asset)){
                asset.Release();
            }
        }

        private AssetBundleFile FindOrCreateAssetBundleFile(string assetBundleName, LoadType loadType, bool mainAssetBundle = true) {
            if (loadType == LoadType.None) {
                return null;
            }

            if (!loadingFiles.TryGetValue(assetBundleName, out var file) &&
                !loadedFiles.TryGetValue(assetBundleName, out file)) {
                file = PoolManager.Instance.GetClass<AssetBundleFile>(assetBundleName);
                file.onReleaseZeroRefCount = OnFileReleaseZeroRefCount;
                file.onAssetZeroRefCount = OnAssetZeroRefCount;
                
                if (loadType == LoadType.Sync) {
                    loadedFiles.Add(assetBundleName, file);
                }
                else {
                    loadingFiles.Add(assetBundleName, file);
                }

                if (mainAssetBundle) {
                    var dependencies = manifest.GetAllDependencies(assetBundleName);
                    foreach (var dependency in dependencies) {
                        var temp = FindOrCreateAssetBundleFile(dependency, loadType, false);
                        file.dependencies.Add(temp);
                    }
                }
            }

            if (mainAssetBundle) {
                file.LoadFile(loadType);
            }

            return file;
        }

        public static string GetAssetBundlePath(string assetBundleName) {
            return $"{assetBundleRootPath}/{assetBundleName}";
        }

        private void OnFileReleaseZeroRefCount(RefCounter refCounter) {
            if (refCounter is AssetBundleFile assetBundleFile) {
                loadedFiles.Remove(assetBundleFile.assetBundleName);

                foreach (var dependency in assetBundleFile.dependencies) {
                    dependency.Release();
                }
                
                PoolManager.Instance.ReleaseClass(assetBundleFile);
            }
        }

        private void OnAssetZeroRefCount(Asset asset) {
            assetIdMaps.Remove(asset.id);
        }

        public override void Dispose() {
            manifest = null;
            assetBundleRootPath = "";

            recorders.Clear();
            loadedFiles.Clear();
            loadingFiles.Clear();
            assetIdMaps.Clear();
            loadAsyncInfos.Clear();

            AssetBundleFile.onLoadedAssetAsync = null;
            AssetBundleFile.onLoadedSubAssetAsync = null;
            AssetBundleFile.onLoadedWithSubAssetsAsync = null;

            AssetBundle.UnloadAllAssetBundles(true);
        }

#if UNITY_EDITOR
        public override string ToString() {
            var builder = new System.Text.StringBuilder();
            builder.AppendLine("Loaded AssetBundle Files-----------");
            foreach (var file in loadedFiles.Values) {
                builder.AppendLine($"path: {file.assetBundleName}   ref: {file.refCount}");
            }

            builder.AppendLine("\nLoading AssetBundle Files-----------");
            foreach (var file in loadingFiles.Values) {
                builder.AppendLine($"path: {file.assetBundleName}   ref: {file.refCount}");
                builder.AppendLine(file.ToString());
            }

            builder.AppendLine("\nAsset ID Maps-----------");
            foreach (var asset in assetIdMaps.Values) {
                builder.AppendLine($"id : {asset.id}   name: {asset.name}");
            }

            return builder.ToString().TrimEnd('\n', '\r');
        }
#endif
    }
}