using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.Networking;

namespace Framework.Core
{
    internal abstract class AssetLoader
    {
        protected readonly AssetsManifest assetsManifest = new AssetsManifest();
        protected readonly Dictionary<string, Asset> allAssets = new Dictionary<string, Asset>(64);
        protected readonly List<Asset> loadingAssets = new List<Asset>(64);
        private bool initialized;
#if UNITY_EDITOR
        public string rootPath { get; private set; }
#endif
        
        public virtual Operation InitializeAsync()
        {
            var operation = new InitializeOperation(this);
            operation.OnComplete += _ =>
            {
                if (!operation.isError)
                {
                    initialized = true;
                }
            };
            
            return operation;
        }

        public virtual Asset LoadAsset(string path, bool async)
        {
            if (path.StartsWith("http://") || path.StartsWith("https://"))
            {
                if (!allAssets.TryGetValue(path, out var asset))
                {
                    asset = new WebAsset(path);
                    allAssets.Add(path, asset);
                    AddToLoadingAsset(asset);
                    asset.Load(async);
                }

                asset.Retain();
                return asset;
            }

            return null;
        }

        protected void AddToLoadingAsset(Asset asset)
        {
            foreach (var a in loadingAssets)
            {
                if (a.name == asset.name)
                {
                    return;
                }
            }

            loadingAssets.Add(asset);
        }

        public virtual Asset LoadScene(string path)
        {
            return null;
        }

        public void DeleteDownloadAssets()
        {
            IOUtility.ClearDirectory(GetAssetDownloadPath());
        }

        public void DeleteDownloadAssets(string[] deleteAssets)
        {
            if (deleteAssets == null || deleteAssets.Length == 0)
            {
                return;
            }
            
            var downloadPath = GetAssetDownloadPath();
            foreach (var asset in deleteAssets)
            {
                IOUtility.DeleteFile($"{downloadPath}/{asset}", true);
            }
        }

        public virtual string GetAssetLoadName(string asset)
        {
            return "";
        }

        public virtual string GetAssetLoadPath(string asset)
        {
            return "";
        }

        public virtual string GetAssetDownloadPath()
        {
            return assetsManifest.GetDownloadPath();
        }

        public virtual AsyncOperation UnloadUnusedAssets()
        {
            var assets = allAssets.Values.Where(asset => !asset.inUse).ToList();
            foreach (var asset in assets)
            {
                allAssets.Remove(asset.name);
                asset.Dispose();
            }

            var operation = Resources.UnloadUnusedAssets();
            //GC.Collect();
            return operation;
        }

        public virtual void Update()
        {
            if (!initialized || loadingAssets.Count == 0)
            {
                return;
            }

            for (int i = 0; i < loadingAssets.Count; i++)
            {
                var asset = loadingAssets[i];
                if (!asset.Update())
                {
                    loadingAssets.RemoveAt(i);
                    --i;
                }
            }
        }

        public virtual void Dispose()
        {
            allAssets.Clear();
            loadingAssets.Clear();
        }

        private class InitializeOperation : Operation
        {
            private readonly AssetLoader assetLoader;
            private State state;
            private UnityWebRequest webRequest;

            public InitializeOperation(AssetLoader assetLoader)
            {
                this.assetLoader = assetLoader;
#if UNITY_EDITOR
                ParseRootPath();
#endif
                state = State.Wait;
                LoadAssetsManifest();
            }
            
#if UNITY_EDITOR
            private void ParseRootPath()
            {
                var assemblies = System.AppDomain.CurrentDomain.GetAssemblies();
                foreach (var assembly in assemblies)
                {
                    var type = assembly.GetType("Framework.Editor.AssetSettings", false, false);
                    if (type == null)
                    {
                        continue;
                    }
                    
                    var settings = type.InvokeMember("GetDefault", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, null);
                    if (settings != null)
                    {
                        var path = type.InvokeMember("rootPath", BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetField, null, settings, null);
                        if (path != null)
                        {
                            assetLoader.rootPath = path.ToString();
                        }
                    }
                    
                    break;
                }
            }
#endif

            private bool Version()
            {
#if !UNITY_EDITOR
                var lastVersion = UnityEngine.PlayerPrefs.GetString("AppVersion", "");
                if (UnityEngine.Application.version != lastVersion)
                {
                    Log.Error($"clear last version({lastVersion}) assets");
                    IOUtility.ClearDirectory(PathUtility.HotAssetBundlePath);
                    UnityEngine.PlayerPrefs.SetString("AppVersion", UnityEngine.Application.version);
                    UnityEngine.PlayerPrefs.Save();
                }
#endif

                return false;
            }

            private bool LoadAssetsManifest()
            {
#if UNITY_EDITOR
                if (assetLoader is AssetDatabaseLoader)
                {
                    state = State.End;
                    return false;
                }
#endif
                
                if (state == State.Wait)
                {
                    var path = AssetsManifest.runtimeDownloadFile;
                    if (!System.IO.File.Exists(path))
                    {
                        path = AssetsManifest.runtimeLoadFile;
                    }

                    webRequest = UnityWebRequest.Get(path);
                    webRequest.SendWebRequest();
                    state = State.AssetsManifest;
                    return true;
                }

                if (state == State.AssetsManifest)
                {
                    if (!webRequest.isDone)
                    {
                        return true;
                    }

                    var buffer = new BinaryBuffer(webRequest.downloadHandler.data);
                    assetLoader.assetsManifest.OnDeserialize(buffer);
                    webRequest.Dispose();
                    webRequest = null;
                }

                state = State.End;
                return false;
            }

            public override bool MoveNext()
            {
                if (isDone)
                {
                    return false;
                }

                var result = LoadAssetsManifest();
                if (result)
                {
                    return true;
                }

                isDone = state == State.End;
                if (isDone)
                {
                    InvokeComplete();
                }

                return !isDone;
            }

            private enum State
            {
                Wait,
                Version,
                AssetsManifest,
                End,
            }
        }
    }
}