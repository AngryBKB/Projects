using System.Linq;
using UnityEngine;
using System.Collections.Generic;
using Object = UnityEngine.Object;

namespace Framework.Core {
    internal class AssetBundleLoader : AssetLoader {
        private readonly Dictionary<string, string[]> directDependencies = new Dictionary<string, string[]>();
        
        private readonly Dictionary<int, Asset> assetIdMaps = new Dictionary<int, Asset>();
        private readonly Dictionary<string, AssetBundleRecorder> recorders = new Dictionary<string, AssetBundleRecorder>();
        private readonly Dictionary<string, AssetBundleFile> preparedFiles = new Dictionary<string, AssetBundleFile>();
        private readonly Dictionary<string, AssetBundleFile> preparingFiles = new Dictionary<string, AssetBundleFile>();
        private readonly Dictionary<string, AssetBundleFile> loadingFiles = new Dictionary<string, AssetBundleFile>();
        private readonly Dictionary<string, List<AssetAsyncLoadInfo>> loadAsyncInfos = new Dictionary<string, List<AssetAsyncLoadInfo>>();

        public override void Init() {
            var configBytes = IOUtility.ReadAllBytes(PathUtility.AssetBundleRecorderFilePath);
            var buffer = new BinaryBuffer(configBytes);

            var count = buffer.ReadInt();
            for (var i = 0; i < count; i++) {
                var recorder = new AssetBundleRecorder {
                    path = buffer.ReadString(),
                    assetName = buffer.ReadString(),
                    assetBundleName = buffer.ReadString()
                };
            
                recorders.Add(recorder.path, recorder);
            }

            count = buffer.ReadInt();
            for (var i = 0; i < count; i++) {
                directDependencies.Add(buffer.ReadString(), buffer.ReadStringArray());
            }

            AssetBundleFile.onLoadedAssetAsync = OnLoadedAssetAsync;
            AssetBundleFile.markNeedLoadingAssetFile = MarkNeedLoadingAssetFile;
        }

        public override void Update() {
            var temps = new List<string>();
            foreach (var file in preparingFiles) {
                if (file.Value.isReady) {
                    temps.Add(file.Key);
                }
            }

            foreach (var temp in temps) {
                var assetBundleFile = preparingFiles[temp];
                preparingFiles.Remove(temp);
                preparedFiles.Add(temp, assetBundleFile);
            }

            temps.Clear();

            var keys = loadingFiles.Keys.ToArray();
            foreach (var key in keys) {
                var file = loadingFiles[key];
                if (file.Update()) {
                    temps.Add(key);
                }
            }
            
            // foreach (var file in loadingFiles) {
            //     if (file.Value.Update()) {
            //         temps.Add(file.Key);
            //     }
            // }

            foreach (var temp in temps) {
                loadingFiles.Remove(temp);
            }
            
            temps.Clear();
        }
        
        private void MarkNeedLoadingAssetFile(AssetBundleFile file) {
            loadingFiles[file.assetBundleName] = file;
        }
        
        public override T LoadAsset<T>(string path, string subAssetName) {
            if (!recorders.TryGetValue(path, out var recorder)) {
                return null;
            }
            
            var file = GetAssetBundleFile(recorder.assetBundleName, false);
            var asset = file.LoadAsset(recorder.assetName);
            if (asset == null) {
                return null;
            }

            var assetName = subAssetName;
            var main = false;
            
            if (string.IsNullOrEmpty(subAssetName)) {
                assetName = recorder.assetName;
                main = true;
            }
            
            var obj = asset.GetAsset(assetName, main);
            if (!(obj is T result)) {
                return null;
            }
            
            asset.Retain();
            assetIdMaps[obj.GetHashCode()] = asset;
            return result;
        }

        public override void LoadAssetAsync<T>(string path, Callback<Object> onLoadedAsset, string subAssetName) {
            if (onLoadedAsset == null) {
                return;
            }
            
            if (!recorders.TryGetValue(path, out var recorder)) {
                onLoadedAsset.SafeInvoke(null);
                return;
            }
            
            if (!loadAsyncInfos.TryGetValue(recorder.assetName, out var asyncInfos)) {
                asyncInfos = new List<AssetAsyncLoadInfo>();
                loadAsyncInfos.Add(recorder.assetName, asyncInfos);
            }
            
            var assetName = subAssetName;
            var main = 1;
            
            if (string.IsNullOrEmpty(subAssetName)) {
                assetName = recorder.assetName;
                main = 0;
            }

            var info = PoolManager.Instance.GetClass<AssetAsyncLoadInfo>(assetName, main, typeof(T), onLoadedAsset, null);
            asyncInfos.Add(info);
            
            var file = GetAssetBundleFile(recorder.assetBundleName, true);
            file.LoadAssetAsync(recorder.assetName);
        }

        public override T[] LoadWithSubAssets<T>(string path) {
            if (!recorders.TryGetValue(path, out var recorder)) {
                return null;
            }

            var file = GetAssetBundleFile(recorder.assetBundleName, false);
            var asset = file.LoadAsset(recorder.assetName);
            if (asset == null) {
                return null;
            }

            var assets = asset.GetAssets();
            
            var objs = new List<T>();
            foreach (var obj in assets) {
                if (!(obj is T result)) {
                    continue;
                }

                objs.Add(result);
                assetIdMaps[obj.GetHashCode()] = asset;
                asset.Retain();
            }

            return objs.ToArray();
        }

        public override void LoadWithSubAssetsAsync<T>(string path, Callback<Object[]> onLoadedWithSubAssets) {
            if (onLoadedWithSubAssets == null) {
                return;
            }

            if (!recorders.TryGetValue(path, out var recorder)) {
                onLoadedWithSubAssets.SafeInvoke(null);
                return;
            }

            var assetName = recorder.assetName;
            if (!loadAsyncInfos.TryGetValue(assetName, out var asyncInfos)) {
                asyncInfos = new List<AssetAsyncLoadInfo>();
                loadAsyncInfos.Add(assetName, asyncInfos);
            }

            asyncInfos.Add(PoolManager.Instance.GetClass<AssetAsyncLoadInfo>("", 2, typeof(T), null, onLoadedWithSubAssets));

            var file = GetAssetBundleFile(recorder.assetBundleName, true);
            file.LoadAsset(assetName);
        }

        private void OnLoadedAssetAsync(string assetName, Asset asset) {
            if (!loadAsyncInfos.TryGetValue(assetName, out var asyncInfos)) {
                return;
            }

            loadAsyncInfos.Remove(assetName);
            if (asset != null) {
                foreach (var info in asyncInfos) {
                    if (info.main == 0) {
                        var obj = asset.GetAsset(info.assetName);
                        if (info.type.IsInstanceOfType(obj)) {
                            asset.Retain();
                            assetIdMaps[obj.GetHashCode()] = asset;
                        }
                        
                        info.onLoadedAsset.SafeInvoke(obj);
                    }
                    else if (info.main == 1) {
                        var obj = asset.GetAsset(info.assetName, false);
                        if (info.type.IsInstanceOfType(obj)) {
                            asset.Retain();
                            assetIdMaps[obj.GetHashCode()] = asset;
                        }
                        
                        info.onLoadedAsset.SafeInvoke(obj);
                    }
                    else if (info.main == 2) {
                        var temps = asset.GetAssets();
                        var objs = new List<Object>();
                        foreach (var temp in temps) {
                            if (!info.type.IsInstanceOfType(temp)) {
                                continue;
                            }
                            
                            objs.Add(temp);
                            asset.Retain();
                            assetIdMaps[temp.GetHashCode()] = asset;
                        }

                        info.onLoadedWithSubAssets.SafeInvoke(objs.ToArray());
                    }

                    PoolManager.Instance.ReleaseClass(info);
                }
            }
            else {
                foreach (var info in asyncInfos) {
                    info.onLoadedAsset.SafeInvoke(null);
                    if (info.main == 0 || info.main == 1) {
                        info.onLoadedAsset.SafeInvoke(null);
                    }
                    else if (info.main == 2) {
                        info.onLoadedWithSubAssets.SafeInvoke(null);
                    }
                    
                    PoolManager.Instance.ReleaseClass(info);
                }
            }
        }

        public override void UnloadAsset(Object obj) {
            if (obj == null) {
                return;
            }
            
            var id = obj.GetHashCode();
            if (!assetIdMaps.TryGetValue(id, out var asset)) {
                return;
            }
            
            if (asset.Release()) {
                assetIdMaps.Remove(id);
            }
        }

        private AssetBundleFile GetAssetBundleFile(string assetBundleName, bool async, bool mainAssetBundle = true) {
            if (!preparingFiles.TryGetValue(assetBundleName, out var file) &&
                !preparedFiles.TryGetValue(assetBundleName, out file)) {
                file = PoolManager.Instance.GetClass<AssetBundleFile>(assetBundleName);
                file.onReleaseZeroRef = OnFileReleaseZeroRef;

                if (async) {
                    preparingFiles.Add(assetBundleName, file);
                }
                else {
                    preparedFiles.Add(assetBundleName, file);
                }

                var dependencies = directDependencies[assetBundleName]; //GetDirectDependencies(assetBundleName);
                foreach (var dependency in dependencies) {
                    var temp = GetAssetBundleFile(dependency, async, false);
                    file.dependencies.Add(temp);
                    temp.Retain();
                }
            }

            if (mainAssetBundle) {
                file.LoadFile(async);
            }
            
            return file;
        }

//        private string[] GetDirectDependencies(string assetBundleName) {
//            directDependencies.TryGetValue(assetBundleName, out var dependencies);
//            return dependencies;
//        }

        public static string GetAssetBundlePath(string assetBundleName) {
            var path = $"{PathUtility.HotAssetBundlePath}/{assetBundleName}";
            return System.IO.File.Exists(path) ? path : $"{PathUtility.LocalAssetBundlePath}/{assetBundleName}";
        }

        private void OnFileReleaseZeroRef(RefCounter counter) {
            if (counter is AssetBundleFile assetBundleFile) {
                preparedFiles.Remove(assetBundleFile.assetBundleName);
            }
            
            PoolManager.Instance.ReleaseClass(counter);
        }

        public override void Dispose() {
            //PoolManager.Instance.ReleaseAllClass<AssetBundleFile>();
            recorders.Clear();
            preparedFiles.Clear();
            preparingFiles.Clear();
            loadingFiles.Clear();
            assetIdMaps.Clear();
            loadAsyncInfos.Clear();

            AssetBundleFile.onLoadedAssetAsync = null;
            AssetBundleFile.markNeedLoadingAssetFile = null;
            AssetBundle.UnloadAllAssetBundles(true);
            base.Dispose();
        }

#if UNITY_EDITOR
        public override string ToString() {
            var builder = new System.Text.StringBuilder();
            builder.AppendLine("Prepared AssetBundle Files-----------");
            foreach (var file in preparedFiles.Values) {
                builder.AppendLine($"path:{file.assetBundleName}  ref:{file.refCount}  {file}");
            }

            builder.AppendLine("\nPreparing AssetBundle Files-----------");
            foreach (var file in preparingFiles.Values) {
                builder.AppendLine($"path:{file.assetBundleName}  ref:{file.refCount}");
                builder.AppendLine(file.ToString());
            }

            builder.AppendLine("\nAsset ID Maps-----------");
            foreach (var asset in assetIdMaps.Values) {
                builder.AppendLine($"id:{asset.id}  name:{asset.name}");
            }

            return builder.ToString().TrimEnd('\n', '\r');
        }
#endif
    }
}