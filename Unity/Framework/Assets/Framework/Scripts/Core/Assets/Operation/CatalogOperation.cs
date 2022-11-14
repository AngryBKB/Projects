using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace Framework.Core
{
    internal abstract partial class AssetLoader
    {
        public class CatalogOperation : AssetOperation
        {
            public AssetsCatalog assetsCatalog;
            private UnityWebRequest webRequest;

            public bool hasResult
            {
                get
                {
                    return isDone && !isError && assetsCatalog.hasResult;
                }
            }
            
            internal CatalogOperation(AssetLoader assetLoader) : base(assetLoader)
            {
            }

            public override IEnumerator Run()
            {
#if UNITY_EDITOR
                if (!GameEntry.assets.checkUpdateAssets)
                {
                    Done();
                    yield break;
                }
#endif
                
                webRequest = UnityWebRequest.Get($"{assetLoader.GeAssettDownloadUrl()}/{AssetsCatalog.AssetsCatalogName}");
                yield return webRequest.SendWebRequest();
                if (webRequest.responseCode == 404)
                {
                    //TODO
                    Done();
                    yield break;
                }

                if (webRequest.IsError())
                {
                    isError = true;
                    Debug.LogError(webRequest.error);
                    Done();
                }
                else
                {
                    var buffer = new BinaryBuffer(webRequest.downloadHandler.data);
                    assetsCatalog.OnDeserialize(buffer);
                    webRequest.Dispose();

                    if (!assetsCatalog.hasResult)
                    {
                        assetLoader.DeleteDownloadAssets();
                        Done();
                        yield break;
                    }
                    
                    var loadPath = $"{assetLoader.GetAssetDownloadPath()}/{AssetsCatalog.AssetsCatalogName}";
                    if (!File.Exists(loadPath))
                    {
                        Done();
                        yield break;
                    }
                    
                    webRequest = UnityWebRequest.Get(loadPath);
                    yield return webRequest.SendWebRequest();

                    var localAssetsCatalog = new AssetsCatalog();
                    buffer = new BinaryBuffer(webRequest.downloadHandler.data);
                    localAssetsCatalog.OnDeserialize(buffer);

                    if (!localAssetsCatalog.hasResult)
                    {
                        Done();
                        yield break;
                    }

                    var deleteAssets = new List<string>();
                    foreach (var catalog in localAssetsCatalog.catalogs)
                    {
                        if (!Array.Exists(assetsCatalog.catalogs, c => c.name == catalog.name))
                        {
                            deleteAssets.Add(catalog.name);
                        }
                    }

                    if (deleteAssets.Count > 0)
                    {
                        assetLoader.DeleteDownloadAssets(deleteAssets.ToArray());
                    }
                    
                    Done();
                }
            }

            private void Done()
            {
                if (webRequest != null)
                {
                    webRequest.Dispose();
                    webRequest = null;
                }
                
                isDone = true;
                InvokeComplete();
            }
        }
    }
}