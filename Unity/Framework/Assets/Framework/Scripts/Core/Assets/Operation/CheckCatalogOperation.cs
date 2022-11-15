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
        public class CheckCatalogOperation : AssetOperation
        {
            public AssetsCatalog assetsCatalog;
            private UnityWebRequest webRequest;
            public AssetCatalog[] downloadCatalogs;

            public bool hasResult
            {
                get
                {
                    return isDone && !isError && assetsCatalog.hasResult;
                }
            }

            public int downloadSize
            {
                get
                {
                    if (downloadCatalogs == null || downloadCatalogs.Length == 0)
                    {
                        return 0;
                    }
                    
                    var size = 0;
                    foreach (var catalog in downloadCatalogs)
                    {
                        size += catalog.size;
                    }
            
                    return size;
                }
            }
            
            internal CheckCatalogOperation(AssetLoader assetLoader) : base(assetLoader)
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
                
                webRequest = UnityWebRequest.Get(assetLoader.GeAssetDownloadUrl(AssetsCatalog.AssetsCatalogName));
                yield return webRequest.SendWebRequest();
                if (webRequest.responseCode == 404)
                {
                    //TODO
                    Log.Error(webRequest.error);
                    Done();
                    yield break;
                }

                if (webRequest.IsError() || webRequest.downloadHandler.data == null)
                {
                    isError = true;
                    Log.Error(webRequest.error);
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

                    downloadCatalogs = assetsCatalog.catalogs;
                    var loadPath = assetLoader.GetAssetDownloadPath(AssetsCatalog.AssetsCatalogName);
                    if (!File.Exists(loadPath))
                    {
                        Done();
                        yield break;
                    }
                    
                    webRequest = UnityWebRequest.Get(loadPath);
                    yield return webRequest.SendWebRequest();

                    if (webRequest.downloadHandler.data == null)
                    {
                        Done();
                        yield break;
                    }

                    var localAssetsCatalog = new AssetsCatalog();
                    buffer = new BinaryBuffer(webRequest.downloadHandler.data);
                    localAssetsCatalog.OnDeserialize(buffer);

                    if (!localAssetsCatalog.hasResult)
                    {
                        Done();
                        yield break;
                    }

                    var deleteAssets = new List<string>();
                    var downloadAssets = new List<AssetCatalog>();
                    foreach (var catalog in localAssetsCatalog.catalogs)
                    {
                        if (!Array.Exists(assetsCatalog.catalogs, c => c.name == catalog.name))
                        {
                            deleteAssets.Add(catalog.name);
                        }
                    }

                    foreach (var catalog in assetsCatalog.catalogs)
                    {
                        var index = Array.FindLastIndex(localAssetsCatalog.catalogs, c => c.name == catalog.name);
                        if (index < 0 || localAssetsCatalog.catalogs[index].hash != catalog.hash)
                        {
                            downloadAssets.Add(catalog);
                        }
                    }

                    if (deleteAssets.Count > 0)
                    {
                        assetLoader.DeleteDownloadAssets(deleteAssets.ToArray());
                    }

                    downloadCatalogs = downloadAssets.ToArray();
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