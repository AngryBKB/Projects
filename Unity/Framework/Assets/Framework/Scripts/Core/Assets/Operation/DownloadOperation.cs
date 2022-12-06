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
            private readonly int maxTryCount;
            private readonly int maxDownloadCount;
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
                        size += asset.downloadedSize;
                    }

                    return size;
                }
            }

            private List<int> downloadedAssets;
            private List<DownloadAsset> downloadingAssets;
            private List<DownloadAsset> unusedDownloadAssets;

            internal DownloadOperation(AssetLoader assetLoader, AssetCatalog[] catalogs, int maxDownloadCount, int maxTryCount) : base(assetLoader)
            {
                this.catalogs = catalogs;
                this.maxDownloadCount = Math.Max(1, maxDownloadCount);
                this.maxTryCount = Math.Max(1, maxTryCount);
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
                unusedDownloadAssets = new List<DownloadAsset>(maxDownloadCount);

                for (var i = 0; i < maxDownloadCount; i++)
                {
                    unusedDownloadAssets.Add(new DownloadAsset());
                }
                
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
                    var request = UnityWebRequest.Get($"file://{assetLoader.GetAssetDownloadPath(AssetsManifest.AssetsManifestName)}");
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
                    var downloadAsset = FindUnunsedDownloadAsset();
                    downloadAsset.Start(downloadedIndex, assetLoader.GetAssetDownloadUrl(catalog.name), assetLoader.GetAssetDownloadPath(catalog.name), (ulong)catalog.size, catalog.hash);
                    downloadingAssets.Add(downloadAsset);
                    downloadedIndex += 1;
                }

                for (var i = 0; i < downloadingAssets.Count; i++)
                {
                    var downloadAsset = downloadingAssets[i];
                    if (!downloadAsset.isDone)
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
                        downloadAsset.Dispose();
                        unusedDownloadAssets.Add(downloadAsset);
                    }
                }

                isDone = downloadedAssets.Count == catalogs.Length;
            }

            private DownloadAsset FindUnunsedDownloadAsset()
            {
                if (unusedDownloadAssets.Count > 0)
                {
                    var asset = unusedDownloadAssets[unusedDownloadAssets.Count - 1];
                    unusedDownloadAssets.RemoveAt(unusedDownloadAssets.Count - 1);
                    return asset;
                }
                
                return null;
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
            private DownloadRequest request;
            public int index { get; private set; }
            public int tryCount { get; private set; }

            public int downloadedSize
            {
                get { return (int)request.downloadedBytes; }
            }

            public bool isError
            {
                get
                {
                    if (request == null)
                    {
                        return false;
                    }
                    
                    return request.isError;
                }
            }

            public bool isDone
            {
                get
                {
                    if (request == null)
                    {
                        return false;
                    }
                    
                    return request.isDone;
                }
            }

            public void Start(int i, string url, string savePath, ulong size, string md5)
            {
                index = i;
                tryCount += 1;
                request = GameEntry.downloader.Download(url, savePath, size, md5);//new DownloadRequest(url, savePath, size, md5);
                request.Start();
            }

            public void Restart()
            {
                tryCount += 1;
                request.Restart();
            }

            public void Dispose()
            {
                tryCount = 0;
                request.Dispose();
                request = null;
            }
        }
    }
}