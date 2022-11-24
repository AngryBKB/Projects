using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Networking;

namespace Framework.Core
{
    internal abstract partial class AssetLoader
    {
        public class DownloadOperation : AssetOperation
        {
            private readonly AssetCatalog[] catalogs;
            public int maxTryCount;
            public int maxDownloadCount;
            private int downloadedIndex;

            public int downloadedBytes
            {
                get
                {
                    var size = 0;
                    foreach (var index in downloadedAssets)
                    {
                        size += catalogs[index].size;
                    }

                    foreach (var asset in downloadingAssets)
                    {
                        size += asset.downloadSize;
                    }

                    return size;
                }
            }

            private List<int> downloadedAssets;
            private List<DownloadAsset> downloadingAssets;

            internal DownloadOperation(AssetLoader assetLoader, AssetCatalog[] catalogs) : base(assetLoader)
            {
                this.catalogs = catalogs;
            }

            public override IEnumerator Run()
            {
                if (catalogs == null || catalogs.Length == 0)
                {
                    OperationDone();
                    yield break;
                }

                downloadedAssets = new List<int>(catalogs.Length);
                downloadingAssets = new List<DownloadAsset>(maxDownloadCount);
                var isDownloadAssetsManifest = Array.Exists(catalogs, c => c.name == AssetsManifest.AssetsManifestName);
                
                while (!isDone && !isError)
                {
                    Update();
                    yield return null;
                }

                if (!isError && isDownloadAssetsManifest
#if UNITY_EDITOR
                    && assetLoader.loaderType == AssetLoaderType.AssetBundle
#endif
                    )
                {
                    var request = UnityWebRequest.Get(assetLoader.GetAssetDownloadPath(AssetsManifest.AssetsManifestName));
                    yield return request.SendWebRequest();
                    if (request.IsError())
                    {
                        isError = true;
                    }
                    else
                    {
                        var buffer = new BinaryBuffer(request.downloadHandler.data);
                        assetLoader.assetsManifest.OnDeserialize(buffer);
                    }
                    
                    request.Dispose();
                }

                OperationDone();
            }

            private void Update()
            {
                if (downloadingAssets.Count < maxDownloadCount && downloadedIndex < catalogs.Length)
                {
                    var catalog = catalogs[downloadedIndex];
                    var downloadAsset = new DownloadAsset(downloadedIndex, assetLoader.GetAssetDownloadUrl(catalog.name), assetLoader.GetAssetDownloadPath(catalog.name), catalog.hash, catalog.size);
                    downloadingAssets.Add(downloadAsset);
                    downloadAsset.Download();
                    downloadedIndex += 1;
                }
                
                for (var i = 0; i < downloadingAssets.Count; i++)
                {
                    var downloadAsset = downloadingAssets[i];
                    if (downloadAsset.Update())
                    {
                        continue;
                    }

                    if (downloadAsset.isError)
                    {
                        if (downloadAsset.tryCount < maxTryCount)
                        {
                            downloadAsset.Restart();
                        }
                        else
                        {
                            OnDownloadError();
                            return;
                        }
                    }
                    else
                    {
                        downloadingAssets.RemoveAt(i--);
                        downloadedAssets.Add(downloadAsset.index);
                    }
                }
                
                isDone = downloadedAssets.Count == catalogs.Length;
            }

            private void OnDownloadError()
            {
                isError = true;
                ClearDownload();
            }

            private void ClearDownload()
            {
                foreach (var download in downloadingAssets)
                {
                    download.Dispose();
                }

                downloadingAssets.Clear();
            }

            public override void Dispose()
            {
                ClearDownload();
            }
        }

        private class DownloadAsset
        {
            private DownloadAgent agent;
            public int index { get; private set; }
            public int tryCount { get; private set; }
            public int downloadSize
            {
                get { return (int) agent.downloadSize; }
            }
            
            public bool isError
            {
                get { return agent.isError; }
            }

            public DownloadAsset(int index, string remotePath, string localPath, string md5, int remoteSize)
            {
                this.index = index;
                agent = new DownloadAgent(remotePath, localPath, md5, remoteSize);
            }
            
            public void Download()
            {
                tryCount += 1;
                agent.Download();
            }

            public void Restart()
            {
                tryCount += 1;
                agent.Restart();
            }

            public bool Update()
            {
                return agent.Update();
            }

            public void Dispose()
            {
                tryCount = 0;
                agent.Dispose();
                agent = null;
            }
        }
    }
}