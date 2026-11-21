using System;
using System.Collections;
using System.Collections.Generic;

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
                    foreach (var asset in downloadingAssets)
                    {
                        size += asset.downloadedSize;
                    }

                    return size;
                }
            }

            private int leftDownloadCount;
            private List<DownloadAsset> downloadingAssets;
            private List<DownloadAsset> unusedDownloadAssets;

            internal DownloadOperation(Context context, int maxDownloadCount, int maxTryCount) : base(context)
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

                leftDownloadCount = context.assetCatalogs.Length;
                downloadingAssets = new List<DownloadAsset>(maxDownloadCount);
                unusedDownloadAssets = new List<DownloadAsset>(maxDownloadCount);

                for (var i = 0; i < maxDownloadCount; i++)
                {
                    unusedDownloadAssets.Add(new DownloadAsset());
                }
                
                while (leftDownloadCount > 0 && !isError)
                {
                    Update();
                    yield return null;
                }

                OperationDone(isError);
            }

            private void Update()
            {
                var count = unusedDownloadAssets.Count;
                if (count > 0 && downloadedIndex < context.assetCatalogs.Length)
                {
                    var downloadAsset = unusedDownloadAssets[count - 1];
                    unusedDownloadAssets.RemoveAt(count - 1);

                    var catalog = context.assetCatalogs[downloadedIndex];
                    downloadAsset.Start(downloadedIndex, context.loader.GetAssetDownloadUrl(catalog.name), context.loader.GetAssetDownloadTempPath(catalog.name), (ulong)catalog.size, catalog.hash, timeout);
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
                        downloadingAssets.RemoveAt(i);
                        i -= 1;
                        leftDownloadCount -= 1;
                        downloadedBytesTemp += context.assetCatalogs[downloadAsset.index].size;
                        downloadAsset.Dispose();
                        unusedDownloadAssets.Add(downloadAsset);
                    }
                }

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
                    request = Downloader.current.Download(url, savePath, size, crc);
                    request.SetTimeout(timeout);
                    request.Start();
                }

                public void Restart()
                {
                    tryCount += 1;
                    Downloader.current.Add(request);
                    request.Restart();
                }

                private void DisposeRequest()
                {
                    if (request != null)
                    {
                        request.Dispose();
                        request = null;
                    }            
                }

                public void Dispose()
                {
                    tryCount = 0;
                    DisposeRequest();
                }
            }
        }
    }
}