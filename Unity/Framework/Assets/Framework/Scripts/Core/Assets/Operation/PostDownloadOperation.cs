using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

namespace Framework.Core
{
    public partial class AssetLoader
    {
        public class PostDownloadOperation : AssetOperation
        {
            private UnityWebRequest webRequest;
            
            internal PostDownloadOperation(AssetLoader assetLoader, Context context) : base(assetLoader, context)
            {
                
            }

            public override IEnumerator Run()
            {
                var isUpdateAssetsManifest = context.assetsCatalog.catalogs != null && Array.Exists(context.assetsCatalog.catalogs, catalog => catalog.name == AssetsManifest.AssetsManifestName);
                if (isUpdateAssetsManifest)
                {
                    yield return InitAssetsManifest($"file://{AssetsManifest.runtimeDownloadFile}");

                    var assetsCatalogPath = assetLoader.GetAssetDownloadPath(AssetsCatalog.AssetsCatalogName);
                    webRequest.Dispose();
                    webRequest = UnityWebRequest.Get($"file://{assetsCatalogPath}");
                    yield return webRequest.SendWebRequest();
                    if (webRequest.IsError())
                    {
                        Debug.LogError(webRequest.error);
                    }
                    else
                    {
                        var data = webRequest.downloadHandler.data;
                        if (data != null)
                        {
                            var buffer = new BinaryBuffer(data);
                            assetLoader.assetsManifest.UpdateAssetsCatalog(buffer);
                        }              
                    }
                }
                else
                {
                    yield return InitAssetsManifest(AssetsManifest.runtimeLoadFile);
                }

                OperationDone();
            }
            
            private IEnumerator InitAssetsManifest(string path)
            {
                webRequest = UnityWebRequest.Get(path);
                yield return webRequest.SendWebRequest();

                var data = webRequest.downloadHandler.data;
                var buffer = new BinaryBuffer(data);
                webRequest.Dispose();

                var hash = HashUtility.CRC32Value(data);
                if (hash != assetLoader.assetsManifest.GetAssetsManifestHash())
                {
                    assetLoader.assetsManifest.OnDeserialize(buffer);
                }
            }
            
            public override void Dispose()
            {
                if (webRequest != null)
                {
                    webRequest.Dispose();
                    webRequest = null;
                }
                
                base.Dispose();
            }
        }
    }
}