using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Networking;

namespace Framework.Core
{
    public partial class AssetLoader
    {
        public class DownloadOperation : AssetOperation
        {
            private readonly int maxTryCount;
            private readonly int maxDownloadCount;
            private readonly float timeout = 10;
            private int downloadedIndex;
            private int downloadedBytesTemp;

            private int downloadedBytes
            {
                get
                {
                    var size = downloadedBytesTemp;
                    // foreach (var index in downloadedAssets)
                    // {
                    //     size += catalogs[index].size;
                    // }

                    foreach (var asset in downloadingAssets)
                    {
                        size += asset.downloadedSize;
                    }

                    return size;
                }
            }

            //private List<int> downloadedAssets;
            private int leftDownloadedCount;
            private List<DownloadAsset> downloadingAssets;
            private List<DownloadAsset> unusedDownloadAssets;

            internal DownloadOperation(AssetLoader assetLoader, Context context, int maxDownloadCount, int maxTryCount) : base(assetLoader, context)
            {
                this.maxDownloadCount = Math.Max(1, maxDownloadCount);
                this.maxTryCount = Math.Max(1, maxTryCount);
            }

            public override IEnumerator Run()
            {
                if (context.assetCatalogs == null || context.assetCatalogs.Length == 0)
                {
                    OperationDone();
                    yield break;
                }

                //downloadedAssets = new List<int>(catalogs.Length);
                leftDownloadedCount = context.assetCatalogs.Length;
                downloadingAssets = new List<DownloadAsset>(maxDownloadCount);
                unusedDownloadAssets = new List<DownloadAsset>(maxDownloadCount);

                for (var i = 0; i < maxDownloadCount; i++)
                {
                    unusedDownloadAssets.Add(new DownloadAsset());
                }

                var isDownloadAssetsManifest = Array.Exists(context.assetCatalogs, c => c.name == AssetsManifest.AssetsManifestName);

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
                if (unusedDownloadAssets.Count > 0 && downloadedIndex < context.assetCatalogs.Length)
                {
                    var downloadAsset = unusedDownloadAssets[unusedDownloadAssets.Count - 1];
                    unusedDownloadAssets.RemoveAt(unusedDownloadAssets.Count - 1);

                    var catalog = context.assetCatalogs[downloadedIndex];
                    downloadAsset.Start(downloadedIndex, assetLoader.GetAssetDownloadUrl(catalog.name), assetLoader.GetAssetDownloadPath(catalog.name), (ulong)catalog.size, catalog.hash, timeout);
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
                        //downloadedAssets.Add(downloadAsset.index);
                        leftDownloadedCount -= 1;
                        downloadedBytesTemp += context.assetCatalogs[downloadAsset.index].size;
                        downloadAsset.Dispose();
                        unusedDownloadAssets.Add(downloadAsset);
                    }
                }

                //isDone = downloadedAssets.Count == catalogs.Length;
                isDone = leftDownloadedCount == 0;
                context.downloadedBytes = downloadedBytes;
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

            private class DownloadAsset
            {
                private DownloadRequest request;
                public int index { get; private set; }
                public int tryCount { get; private set; }

                public int downloadedSize
                {
                    get { return (int)request.GetDownloadedBytes(); }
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

                public void Start(int i, string url, string savePath, ulong size, string crc, float timeout)
                {
                    index = i;
                    tryCount += 1;
                    request = GameEntry.downloader.Download(url, savePath, size, crc);
                    request.SetTimeout(timeout);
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
}