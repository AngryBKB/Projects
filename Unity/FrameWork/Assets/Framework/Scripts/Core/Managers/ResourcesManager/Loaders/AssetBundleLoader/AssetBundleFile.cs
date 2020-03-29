using System;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core {
    public enum LoadType : byte {
        None,
        Sync,
        Async
    }

    internal class AssetBundleFile : RefCounterWithEvent {
        public static Callback<string, Asset> onLoadedAssetAsync;
        public static Callback<string, string, Asset> onLoadedSubAssetAsync;
        public static Callback<string, Asset[]> onLoadedWithSubAssetsAsync;

        public Action<Asset> onAssetZeroRefCount;

        public string assetBundleName { get; private set; }
        public LoadType loadType { get; private set; } = LoadType.None;

        private AssetBundle assetBundle;
        private AssetBundleCreateRequest createRequest;
        private AssetBundleRequest assetRequest;
        
        public readonly List<AssetBundleFile> dependencies = new List<AssetBundleFile>();
        private readonly Dictionary<string, AssetBundleAsset> cachedAssets = new Dictionary<string, AssetBundleAsset>();
        
        private readonly HashSet<string> loadAssetAsync = new HashSet<string>();
        private readonly HashSet<string> loadWithSubAssetsAsync = new HashSet<string>();
        private readonly List<KeyValuePair<string, string>> loadSubAssetAsync = new List<KeyValuePair<string, string>>();

        private bool m_isDone;
        public bool isDone {
            get {
                if (m_isDone) {
                    return true;
                }
                
                if (loadType == LoadType.None) {
                    return false;
                } 
                
                if (loadType == LoadType.Async) {
                    foreach (var dependency in dependencies) {
                        if (!dependency.isDone) {
                            return false;
                        }
                    }

                    if (!createRequest.isDone) {
                        return false;
                    }

                    if (assetBundle == null) {
                        assetBundle = createRequest.assetBundle;
                    }

                    if (assetRequest == null) {
                        assetRequest = assetBundle.LoadAllAssetsAsync();
                    }

                    if (!assetRequest.isDone) {
                        return false;
                    }

                    createRequest = null;
                    assetRequest = null;
                    m_isDone = true;
                }

                return true;
            }
        }

        private AssetBundleFile() {
            
        }

        protected override void OnSpawn(params object[] args) {
            assetBundleName = (string) args[0];
        }

        protected override void OnUnspawn() {
            foreach (var dependency in dependencies) {
                dependency.Release();
            }
            
            foreach (var asset in cachedAssets.Values) {
                PoolManager.Instance.ReleaseClass(asset);
            }

            assetBundle.Unload(true);
            onAssetZeroRefCount = null;
            m_isDone = false;
            createRequest = null;
            assetRequest = null;
            loadType = LoadType.None;
            assetBundleName = "";
            cachedAssets.Clear();
            dependencies.Clear();
            loadAssetAsync.Clear();
            loadSubAssetAsync.Clear();
            loadWithSubAssetsAsync.Clear();
        }

        public void LoadFile(LoadType type) {
            if (type == LoadType.None || type == loadType) {
                return;
            }
            
            var temp = loadType;
            loadType = type;

            if (m_isDone) {
                return;
            }
            
            if (loadType == LoadType.Sync) {
                if (temp == LoadType.Async) {
                    foreach (var dependency in dependencies) {
                        dependency.LoadFile(loadType);
                    }
                
                    if (assetRequest == null) {
                        if (createRequest == null) {
                            assetBundle = AssetBundle.LoadFromFile(AssetBundleLoader.GetAssetBundlePath(assetBundleName));
                        }
                        else {
                            assetBundle = createRequest.assetBundle;
                            createRequest = null;
                        }
                    }
                    else {
                        assetRequest = null;
                    }
                }
                else {
                    foreach (var dependency in dependencies) {
                        dependency.LoadFile(loadType);
                        dependency.Retain();
                    }
            
                    assetBundle = AssetBundle.LoadFromFile(AssetBundleLoader.GetAssetBundlePath(assetBundleName));
                }
                
                assetBundle.LoadAllAssets();
                AllAssetsLoaded();
                m_isDone = true;
            }
            else {
                if (createRequest != null || assetRequest != null) {
                    return;
                }

                createRequest = AssetBundle.LoadFromFileAsync(AssetBundleLoader.GetAssetBundlePath(assetBundleName));
                foreach (var dependency in dependencies) {
                    dependency.LoadFile(loadType);
                    dependency.Retain();
                }
            }
        }

        public Asset LoadAsset(string assetName) {
            return FindAsset(assetName);
        }

        public void LoadAssetAsync(string assetName) {
            if (m_isDone) {
                var asset = LoadAsset(assetName);
                onLoadedAssetAsync?.Invoke(assetName, asset);
            }
            else {
                loadAssetAsync.Add(assetName);
            }
        }

        public Asset LoadSubAsset(string assetName, string subAssetName) {
            Asset subAsset = null;
            
            var asset = FindAsset(assetName);
            if (asset != null) {
                subAsset = asset.GetSubAsset(subAssetName);
            }

            return subAsset;
        }

        public void LoadSubAssetAsync(string assetName, string subAssetName) {
            if (m_isDone) {
                var asset = LoadSubAsset(assetName, subAssetName);
                onLoadedSubAssetAsync?.Invoke(assetName, subAssetName, asset);
            }
            else {
                loadSubAssetAsync.Add(new KeyValuePair<string, string>(assetName, subAssetName));
            }
        }
        
        public Asset[] LoadWithSubAssets(string assetName) {
            Asset[] assets = null;
                
            var asset = FindAsset(assetName);
            if (asset != null) {
                assets = asset.GetAllAssets();
            }

            return assets;
        }

        public void LoadWithSubAssetsAsync(string assetName) {
            if (m_isDone) {
                var assets = LoadWithSubAssets(assetName);
                onLoadedWithSubAssetsAsync?.Invoke(assetName, assets);
            }
            else {
                loadWithSubAssetsAsync.Add(assetName);
            }
        }

        public void AllAssetsLoaded() {
            foreach (var assetName in loadAssetAsync) {
                var asset = FindAsset(assetName);
                onLoadedAssetAsync?.Invoke(assetName, asset);
            }
            
            loadAssetAsync.Clear();

            foreach (var subAssetPair in loadSubAssetAsync) {
                Asset subAsset = null;
                
                var asset = FindAsset(subAssetPair.Key);
                if (asset != null) {
                    subAsset = asset.GetSubAsset(subAssetPair.Value);
                }

                onLoadedSubAssetAsync?.Invoke(subAssetPair.Key, subAssetPair.Value, subAsset);
            }
            
            loadSubAssetAsync.Clear();

            foreach (var assetName in loadWithSubAssetsAsync) {
                Asset[] assets = null;
                
                var asset = FindAsset(assetName);
                if (asset != null) {
                    assets = asset.GetAllAssets();
                }

                onLoadedWithSubAssetsAsync?.Invoke(assetName, assets);
            }
            
            loadWithSubAssetsAsync.Clear();
        }

        private Asset FindAsset(string assetName) {
            if (!cachedAssets.TryGetValue(assetName, out var asset)) {
                var assets = assetBundle.LoadAssetWithSubAssets(assetName);
                if (assets == null || assets.Length == 0) {
                    return null;
                }

                asset = PoolManager.Instance.GetClass<AssetBundleAsset>(new object[] {assets});
                
                asset.onRetainOneRefCount = OnAssetRetainOneRefCount;
                asset.onReleaseZeroRefCount = OnAssetReleaseZeroRefCount;

                cachedAssets[assetName] = asset;
            }

            return asset;
        }

        private void OnAssetRetainOneRefCount(RefCounter refCounter) {
            Retain();
        }
        
        private void OnAssetReleaseZeroRefCount(RefCounter refCounter) {
            if (refCounter is Asset asset) {
                foreach (var subAsset in asset.subAssets.Values) {
                    onAssetZeroRefCount(subAsset);
                }
                
                onAssetZeroRefCount(asset);
            }

            Release();
        }

#if UNITY_EDITOR
        public override string ToString() {
            var builder = new System.Text.StringBuilder();
            foreach (var asset in cachedAssets.Values) {
                if (asset.refCount > 0) {
                    builder.AppendLine($"    name: {asset.name}   ref: {asset.refCount}");
                }
            }
            
            return builder.ToString().TrimEnd('\n', '\r');
        }
#endif
    }
}