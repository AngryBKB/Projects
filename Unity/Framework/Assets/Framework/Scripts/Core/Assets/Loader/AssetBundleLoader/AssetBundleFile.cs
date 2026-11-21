using System.IO;
using Framework.Logger;
using UnityEngine;

namespace Framework.Core
{
    internal class AssetBundleFile : RefCounter
    {
        public AssetBundle assetBundle { get; private set; }
        private AssetBundleCreateRequest createRequest;

        public bool isDone { get; private set; }

        public bool isError { get; private set; }
        
        public float progress { get; protected set; }

        public BundleManifest bundleManifest { get; private set; }

        private BundleStream stream;
        
#if UNITY_EDITOR
        public bool isScene;
#endif
        
        public override bool inUse
        {
            get
            {
                return !isError && base.inUse;
            }
        }

        public AssetBundleFile(BundleManifest bundleManifest)
        {
            this.bundleManifest = bundleManifest;
        }

        public void Load(bool async)
        {
            if (isDone)
            {
                return;
            }

            if (async)
            {
                if (createRequest == null)
                {
                    if (bundleManifest.encryptionMethod == BundleEncryptionMethod.None)
                    {
                        createRequest = AssetBundle.LoadFromFileAsync(bundleManifest.loadPath);
                    }
                    else if (bundleManifest.encryptionMethod == BundleEncryptionMethod.FileOffset)
                    {
                        createRequest = AssetBundle.LoadFromFileAsync(bundleManifest.loadPath, 0, bundleManifest.encryptionKey);
                    }
                    else if (bundleManifest.encryptionMethod == BundleEncryptionMethod.FileStream)
                    {
                        stream = new BundleStream(bundleManifest.encryptionKey, bundleManifest.loadPath, FileMode.Open, FileAccess.Read, FileShare.Read);
                        createRequest = AssetBundle.LoadFromStreamAsync(stream, 0, 8192);
                    }
                }
            }
            else
            {
                if (createRequest == null)
                {
                    if (bundleManifest.encryptionMethod == BundleEncryptionMethod.None)
                    {
                        assetBundle = AssetBundle.LoadFromFile(bundleManifest.loadPath);
                    }
                    else if (bundleManifest.encryptionMethod == BundleEncryptionMethod.FileOffset)
                    {
                        assetBundle = AssetBundle.LoadFromFile(bundleManifest.loadPath, 0, bundleManifest.encryptionKey);
                    }
                    else if (bundleManifest.encryptionMethod == BundleEncryptionMethod.FileStream)
                    {
                        stream = new BundleStream(bundleManifest.encryptionKey, bundleManifest.loadPath, FileMode.Open, FileAccess.Read, FileShare.Read);
                        assetBundle = AssetBundle.LoadFromStream(stream, 0, 8192);
                    }
                }
                else
                {
                    // 异步加载未完成时访问会阻塞（stall）直到加载完成才返回，见 Unity 文档 AssetBundleCreateRequest.assetBundle
                    assetBundle = createRequest.assetBundle;
                    createRequest = null;
                }

                OnAssetBundleLoaded();
            }
        }

        public bool Update()
        {
            if (isDone)
            {
                return false;
            }

            if (!createRequest.isDone)
            {
                progress = createRequest.progress;
                return true;
            }

            assetBundle = createRequest.assetBundle;
            OnAssetBundleLoaded();

            createRequest = null;
            return false;
        }

        private void OnAssetBundleLoaded()
        {
            isDone = true;
            progress = 1;
            isError = assetBundle == null;
            
#if UNITY_EDITOR
            if (!isScene && !isError)
            {
                try
                {
                    var materials = assetBundle.LoadAllAssets<Material>();
                    foreach (var material in materials)
                    {
                        var shader = material.shader;
                        if (shader != null)
                        {
                            material.shader = Shader.Find(shader.name);
                        }
                    }
                }
                catch (System.Exception e)
                {
                    Log.Exception(e);
                }
            }
#endif
        }

        public override void Dispose()
        {
            if (assetBundle != null)
            {
                assetBundle.Unload(true);
                assetBundle = null;
            }

            if (stream != null)
            {
                stream.Dispose();
                stream = null;
            }

            progress = 0;
            isDone = false;
            isError = false;
            createRequest = null;
            bundleManifest = default;
        }
        
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        internal AssetsDebuggerFileData CreateAssetsDebuggerFileData()
        {
            var fileData = new AssetsDebuggerFileData
            {
                bundleName = bundleManifest.bundleName,
                loadPath = bundleManifest.loadPath,
                method = (int)bundleManifest.encryptionMethod,
                key = bundleManifest.encryptionKey,
                refCount = refCount
            };

            if (isDone)
            {
                if (isError)
                {
                    fileData.status = "Failed";
                }
                else
                {
                    fileData.status = "Success";
                }
            }
            else
            {
                fileData.status = "Loading";
            }

            return fileData;
        }
#endif

#if UNITY_EDITOR
        public virtual void ToString(System.Text.StringBuilder builder)
        {
            builder.AppendFormat("name:{0}   loadPath:{1}   ref:{2}   done:{3}   error:{4}\n", bundleManifest.bundleName, bundleManifest.loadPath, refCount, isDone, isError);
        }
#endif
    }
}