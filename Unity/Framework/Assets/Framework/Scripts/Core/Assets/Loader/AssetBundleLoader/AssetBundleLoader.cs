using System;
using UnityEngine;
using System.Collections.Generic;
using Framework.Logger;
using Framework.Pool;
using Object = UnityEngine.Object;

namespace Framework.Core
{
    internal class AssetBundleLoader : AssetLoader
    {
        private readonly Dictionary<int, AssetBundleFile> allFiles = new Dictionary<int, AssetBundleFile>(64);
        
#if UNITY_EDITOR
        public override AssetLoaderType loaderType
        {
            get { return AssetLoaderType.AssetBundle; }
        }
#endif

        public AssetBundleLoader(AssetsMode mode) : base(mode)
        {
            
        }

        private bool CheckAllFiles()
        {
            var fileIds = new Dictionary<int, int>(32);
            foreach (var file in allFiles)
            {
                var id = assetsManifest.FindBundleId(file.Value.bundleManifest.bundleName);
                if (id >= 0)
                {
                    if (id != file.Key)
                    {
                        fileIds.Add(file.Key, id);
                    }
                }
                else
                {
                    return false;
                }
            }

            if (fileIds.Count > 0)
            {
                var files = new Dictionary<int, AssetBundleFile>(fileIds.Count);
                foreach (var id in fileIds)
                {
                    var file = allFiles[id.Key];
                    allFiles.Remove(id.Key);
                    files.Add(id.Value, file);
                }

                foreach (var file in files)
                {
                    allFiles.Add(file.Key, file.Value);
                }   
            }

            return true;
        }
        
        internal override bool CheckAssetsReference()
        {
            if (!CheckAllFiles())
            {
                return false;
            }
            
            foreach (var assets in allAssets.Values)
            {
                foreach (var asset in assets.Values)
                {
                    if (assetsManifest.TryGetValueByAssetName(asset.name, out var assetManifest))
                    {
                        foreach (var bundleID in assetManifest.bundleIDs)
                        {
                            if (allFiles.TryGetValue(bundleID, out var file))
                            {
                                assetsManifest.TryGetValue(bundleID, out var bundleManifest);
                                if (bundleManifest != file.bundleManifest)
                                {
                                    return false;
                                }
                            }
                            else
                            {
                                return false;
                            }
                        }
                    }
                    else
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        public override bool HasAsset(string path)
        {
            return assetsManifest.TryGetValue(path, out AssetManifest _);
        }

        public override Asset LoadAsset(string path, Type type, bool async)
        {
            if (!assetsManifest.TryGetValue(path, out AssetManifest assetManifest))
            {
                Log.ErrorFormat("not exist asset:{0}", path);
                return CreateEmptyAsset(path, type);
            }

            var assetName = assetManifest.assetName;
            var allAsset = allAssets[AssetLoadMode.Asset];
            var assetKey = GetAssetKey(assetName, type);
            if (!allAsset.TryGetValue(assetKey, out var asset))
            {
                if (!TryGetAssetBundleFiles(assetManifest, out var files))
                {
                    return CreateEmptyAsset(path, type);
                }
                
                asset = new AssetBundleAsset(assetName, assetKey, type, files);
#if UNITY_EDITOR
                asset.rootPath = rootPath;
#endif
                allAsset.Add(assetKey, asset);

                if (async)
                {
                    AddToLoadingAsset(asset);
                }
            }

            asset.Retain();
            asset.Load(async);
            return asset;
        }
        
        public override Asset LoadAssetWithSubAssets(string path, Type type, bool async)
        {
            if (!assetsManifest.TryGetValue(path, out AssetManifest assetManifest))
            {
                Log.ErrorFormat("not exist asset:{0}", path);
                return CreateEmptyAsset(path, type);
            }

            var assetName = assetManifest.assetName;
            var allAsset = allAssets[AssetLoadMode.AssetWithSubAssets];
            var assetKey = GetAssetKey(assetName, type);
            if (!allAsset.TryGetValue(assetKey, out var asset))
            {
                if (!TryGetAssetBundleFiles(assetManifest, out var files))
                {
                    return CreateEmptyAsset(path, type);
                }
                
                asset = new AssetBundleSubAsset(assetName, assetKey, type, files);
#if UNITY_EDITOR
                asset.rootPath = rootPath;
#endif
                allAsset.Add(assetKey, asset);

                if (async)
                {
                    AddToLoadingAsset(asset);
                }
            }

            asset.Retain();
            asset.Load(async);
            return asset;
        }

        public override Asset LoadScene(string path)
        {
            if (!assetsManifest.TryGetValue(path, out AssetManifest assetManifest))
            {
                Log.ErrorFormat("not exist scene:{0}", path);
                return CreateEmptyAsset(path, typeof(Object));
            }

            var assetName = assetManifest.assetName;
            var allAsset = allAssets[AssetLoadMode.Scene];
            if (!allAsset.TryGetValue(assetName, out var asset))
            {
                if (!TryGetAssetBundleFiles(assetManifest, out var files))
                {
                    return CreateEmptyAsset(path, typeof(Object));
                }
                
                asset = new AssetBundleSceneAsset(assetName, files);
#if UNITY_EDITOR
                asset.rootPath = rootPath;
#endif
                asset.Load(true);
                allAsset.Add(assetName, asset);
                AddToLoadingAsset(asset);
            }
            else if (!asset.isDone)
            {
                asset.Load(true);
                AddToLoadingAsset(asset);
            }
            
            asset.Retain();
            return asset;
        }
        
        public override AsyncOperation UnloadScene(string path)
        {
            if (!assetsManifest.TryGetValue(path, out AssetManifest assetManifest))
            {
                Log.ErrorFormat("not exist scene:{0}", path);
                return null;
            }
            
            var assetName = assetManifest.assetName;
            var allAsset = allAssets[AssetLoadMode.Scene];
            if (allAsset.TryGetValue(assetName, out var asset) && asset is SceneAsset sceneAsset)
            {
                if (sceneAsset.CheckCanUnload() && sceneAsset.Release())
                {
                    return sceneAsset.UnloadAsync();
                }
            }
            
            return null;
        }

        private bool TryGetAssetBundleFiles(AssetManifest manifest, out AssetBundleFile[] files)
        {
            var length = manifest.bundleIDs.Length;
            files = new AssetBundleFile[length];
            for (var i = 0; i < length; i++)
            {
                if (!RequireAssetBundleFile(manifest.bundleIDs[i], out files[i]))
                {
                    return false;
                }
            }

            return true;
        }

        private bool RequireAssetBundleFile(int bundleID, out AssetBundleFile file)
        {
            if (!allFiles.TryGetValue(bundleID, out file))
            {
                if (assetsManifest.TryGetValue(bundleID, out var bundleManifest))
                {
                    file = new AssetBundleFile(bundleManifest);
                    allFiles.Add(bundleID, file);
                    return true;
                }

                return false;
            }

            return true;
        }

        public override string GetAssetLoadName(string asset)
        {
            if (assetsManifest.TryGetValue(asset, out AssetManifest assetManifest))
            {
                return assetManifest.assetName;
            }

            return "";
        }

        public override string GetAssetLoadPath()
        {
            return assetsManifest.GetLoadPath();
        }

        public override string GetAssetLoadPath(string asset)
        {
            if (assetsManifest.TryGetValue(asset, out BundleManifest bundleManifest))
            {
                return bundleManifest.loadPath;
            }

            return "";
        }

        protected override void UnloadAllAssets()
        {
            base.UnloadAllAssets();
            var ids = ListPool.Get<int>();
            foreach (var file in allFiles)
            {
                if (!file.Value.inUse)
                {
                    ids.Add(file.Key);
                }
            }
            
            foreach (var id in ids)
            {
                var file = allFiles[id];
                allFiles.Remove(id);
                file.Dispose();
            }

            ListPool.Release(ids);
        }

        public override void Dispose()
        {
            base.Dispose();
            
            foreach (var file in allFiles.Values)
            {
                file.Dispose();
            }
            
            allFiles.Clear();
            assetsManifest.Dispose();
            AssetBundle.UnloadAllAssetBundles(true);
        }
        
        
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        public override AssetsDebuggerData CreateAssetsDebuggerAssetData()
        {
            var data = new AssetsDebuggerData
            {
                frame = Time.frameCount,
                assetDatas = new List<AssetsDebuggerAssetData>(allAssets.Count),
                fileDatas = new List<AssetsDebuggerFileData>(allFiles.Count)
            };

            foreach (var allAsset in allAssets.Values)
            {
                foreach (var asset in allAsset.Values)
                {
                    var assetData = asset.CreateAssetsDebuggerAssetData();
                    data.assetDatas.Add(assetData);
                }
            }

            foreach (var file in allFiles.Values)
            {
                var fileData = file.CreateAssetsDebuggerFileData();
                data.fileDatas.Add(fileData);
            }

            return data;
        }
#endif

#if UNITY_EDITOR
        public override void ToString(System.Text.StringBuilder builder)
        {
            builder.AppendLine("AssetBundle Loader:");
            foreach (var allAsset in allAssets)
            {
                builder.AppendFormat("all Assets {0} ({1}):\n", allAsset.Key, allAsset.Value.Count);
                foreach (var asset in allAsset.Value.Values)
                {
                    asset.ToString(builder);
                }
            }

            builder.AppendFormat("\nall AssetBundle Files({0}):\n", allFiles.Count);
            foreach (var file in allFiles.Values)
            {
                file.ToString(builder);
            }
        }
#endif
    }
}