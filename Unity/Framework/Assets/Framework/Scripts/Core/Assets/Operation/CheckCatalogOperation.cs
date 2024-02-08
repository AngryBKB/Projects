using System.Collections;
using Framework.Logger;
using UnityEngine;
using UnityEngine.Networking;

namespace Framework.Core
{
    public partial class AssetLoader
    {
        public class CheckCatalogOperation : AssetOperation
        {
            private const float timeout = 5f;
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
                        if (time >= timeout)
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

                if (webRequest.IsError() || webRequest.downloadHandler.data == null)
                {
                    Log.Error(webRequest.error);
                    OperationDone(true);
                    yield break;
                }

                var checkHash = HashUtility.ToString(webRequest.downloadHandler.data);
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
                    var data = webRequest.downloadHandler.data;
                    var hash = HashUtility.CRC32Value(data);
                    if (hash == checkHash)
                    {
                        context.assetsCatalog.OnDeserialize(new BinaryBuffer(data));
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

                IOUtility.WriteAllBytes(loadPath, webRequest.downloadHandler.data);
                var buffer = new BinaryBuffer(webRequest.downloadHandler.data);
                context.assetsCatalog.OnDeserialize(buffer);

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