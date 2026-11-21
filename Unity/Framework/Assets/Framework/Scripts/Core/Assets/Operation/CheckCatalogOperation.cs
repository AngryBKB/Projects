using System;
using System.Collections;
using Framework.Logger;
using UnityEngine;
using UnityEngine.Networking;
using Framework.Hash;
using Framework.Buffers;

namespace Framework.Core
{
    public partial class AssetLoader
    {
        public class CheckCatalogOperation : AssetOperation
        {
            private const float Timeout = 5f;
            private UnityWebRequest webRequest;

            internal CheckCatalogOperation(Context context) : base(context)
            {
            }

            public override IEnumerator Run()
            {
                yield return WaitWebRequest(context.loader.GetAssetDownloadUrl(AssetsCatalog.AssetsCatalogHashName), failOnError: false);
                if (isDone)
                {
                    yield break;
                }

                var data = webRequest.downloadHandler.data;
                var checkHash = HashUtility.ToString(data);
                if (context.loader.assetsManifest.GetAssetsCatalogHash() == checkHash)
                {
                    context.assetsCatalog = context.loader.assetsManifest.GetAssetsCatalog();
                    OperationDone();
                    yield break;
                }

                // CDN 没有 hash 文件：视为未配置热更，回退到本地 manifest 的 catalog 成功返回
                if (webRequest.responseCode == 404)
                {
                    Log.WarningFormat("assets catalog hash not found on CDN, treat as no hot-update: {0}", webRequest.url);
                    context.assetsCatalog = context.loader.assetsManifest.GetAssetsCatalog();
                    OperationDone();
                    yield break;
                }
                
                var loadPath = context.loader.GetAssetDownloadTempPath(AssetsCatalog.AssetsCatalogName);
                yield return WaitWebRequest(PathUtility.GetFileLoadPath(loadPath), failOnError: false);
                if (isDone)
                {
                    yield break;
                }

                if (!webRequest.IsError() && webRequest.downloadHandler.data != null)
                {
                    data = webRequest.downloadHandler.data;
                    var hash = Crc32Utility.Value(data);
                    if (hash == checkHash)
                    {
                        using var buffer = BinaryBufferPool.Get(data);
                        context.assetsCatalog.OnDeserialize(buffer);
                        OperationDone();
                        yield break;
                    }
                }

                yield return WaitWebRequest(context.loader.GetAssetDownloadUrl(AssetsCatalog.AssetsCatalogName));
                if (isDone)
                {
                    yield break;
                }

                data = webRequest.downloadHandler.data;
                IOUtility.WriteAllBytes(loadPath, data);

                try
                {
                    using var buffer = BinaryBufferPool.Get(data);
                    context.assetsCatalog.OnDeserialize(buffer);
                }
                catch (Exception e)
                {
                    Log.Exception(e);
                    OperationDone(true);
                    yield break;
                }

                OperationDone();
            }

            private IEnumerator WaitWebRequest(string path, bool failOnError = true)
            {
                ClearWebRequest();
                webRequest = UnityWebRequest.Get(path);
                webRequest.SendWebRequest();
                
                var prevDownloaded = 0UL;
                var time = 0f;
                while (!webRequest.isDone)
                {
                    var downloaded = webRequest.downloadedBytes;
                    if (downloaded == prevDownloaded)
                    {
                        time += Time.unscaledDeltaTime;
                        if (time >= Timeout)
                        {
                            ClearWebRequest();
                            OperationDone(true);
                            yield break;
                        }
                    }
                    else
                    {
                        time = 0;
                        prevDownloaded = downloaded;
                    }

                    yield return null;
                }

                if (failOnError && (webRequest.IsError() || webRequest.downloadHandler.data == null))
                {
                    Log.Error(webRequest.error);
                    OperationDone(true);
                    yield break;
                }
            }

            private void ClearWebRequest()
            {
                if (webRequest != null)
                {
                    webRequest.Dispose();
                    webRequest = null;
                }
            }
            
            public override void Dispose()
            {
                ClearWebRequest();
                base.Dispose();
            }
        }
    }
}