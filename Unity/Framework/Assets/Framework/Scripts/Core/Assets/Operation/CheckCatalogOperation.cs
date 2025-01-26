using System.Collections;
using Framework.Logger;
using UnityEngine;
using UnityEngine.Networking;
using Framework.Cryptography;
using Framework.Hash;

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
                webRequest = UnityWebRequest.Get(context.loader.GetAssetDownloadUrl(AssetsCatalog.AssetsCatalogHashName));
                webRequest.SendWebRequest();

                var downloaded = 0UL;
                var time = 0f;
                while (!webRequest.isDone)
                {
                    var prevDownloaded = downloaded;
                    downloaded += webRequest.downloadedBytes;
                    if (prevDownloaded == downloaded)
                    {
                        time += Time.unscaledDeltaTime;
                        if (time >= Timeout)
                        {
                            OperationDone(true);
                            yield break;
                        }   
                    }
                    else
                    {
                        time = 0;
                    }
                    
                    yield return null;
                }

                if (webRequest.responseCode == 404)
                {
                    Log.Error(webRequest.error);
                    OperationDone();
                    yield break;
                }

                var data = webRequest.downloadHandler.data;
                if (webRequest.IsError() || data == null)
                {
                    Log.Error(webRequest.error);
                    OperationDone(true);
                    yield break;
                }

                var checkHash = HashUtility.ToString(data);
                if (context.loader.assetsManifest.GetAssetsCatalogHash() == checkHash)
                {
                    context.assetsCatalog = context.loader.assetsManifest.GetAssetsCatalog();
                    OperationDone();
                    yield break;
                }
                
                var loadPath = context.loader.GetAssetDownloadTempPath(AssetsCatalog.AssetsCatalogName);
                webRequest.Dispose();
                webRequest = UnityWebRequest.Get(PathUtility.GetFileLoadPath(loadPath));
                yield return webRequest.SendWebRequest();
                if (!webRequest.IsError())
                {
                    data = webRequest.downloadHandler.data;
                    var hash = Crc32Utility.Value(data);
                    if (hash == checkHash)
                    {
                        {
                            using var holder = BinaryBufferPool.GetHolder(data);
                            context.assetsCatalog.OnDeserialize(holder.buffer);
                        }
                        OperationDone();
                        yield break;
                    }
                }

                webRequest.Dispose();
                webRequest = UnityWebRequest.Get(context.loader.GetAssetDownloadUrl(AssetsCatalog.AssetsCatalogName));
                yield return webRequest.SendWebRequest();
                if (webRequest.IsError())
                {
                    Log.Error(webRequest.error);
                    OperationDone(true);
                    yield break;
                }

                data = webRequest.downloadHandler.data;
                IOUtility.WriteAllBytes(loadPath, data);
                {
                    using var holder = BinaryBufferPool.GetHolder(data);
                    context.assetsCatalog.OnDeserialize(holder.buffer);
                }

                OperationDone();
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