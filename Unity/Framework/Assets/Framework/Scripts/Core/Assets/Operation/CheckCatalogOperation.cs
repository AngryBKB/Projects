using System.Collections;
using UnityEngine.Networking;

namespace Framework.Core
{
    public partial class AssetLoader
    {
        public class CheckCatalogOperation : AssetOperation
        {
            private UnityWebRequest webRequest;

            internal CheckCatalogOperation(AssetLoader assetLoader, Context context) : base(assetLoader, context)
            {
            }

            public override IEnumerator Run()
            {
                webRequest = UnityWebRequest.Get(assetLoader.GetAssetDownloadUrl(AssetsCatalog.AssetsCatalogHashName));
                yield return webRequest.SendWebRequest();
                if (webRequest.responseCode == 404)
                {
                    //TODO
                    Log.Error(webRequest.error);
                    OperationDone();
                    yield break;
                }

                if (webRequest.IsError() || webRequest.downloadHandler.data == null)
                {
                    isError = true;
                    Log.Error(webRequest.error);
                    OperationDone();
                    yield break;
                }

                var checkHash = HashUtility.ToString(webRequest.downloadHandler.data);
                if (assetLoader.assetsManifest.GetAssetsCatalogHash() == checkHash)
                {
                    context.assetsCatalog = assetLoader.assetsManifest.GetAssetsCatalog();
                    OperationDone();
                    yield break;
                }
                
                var loadPath = assetLoader.GetAssetDownloadPath(AssetsCatalog.AssetsCatalogTempName);
                webRequest.Dispose();
                webRequest = UnityWebRequest.Get($"file://{loadPath}");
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
                webRequest = UnityWebRequest.Get(assetLoader.GetAssetDownloadUrl(AssetsCatalog.AssetsCatalogName));
                yield return webRequest.SendWebRequest();
                if (webRequest.IsError())
                {
                    isError = true;
                    Log.Error(webRequest.error);
                    OperationDone();
                    yield break;
                }

                IOUtility.WriteAllBytes(loadPath, webRequest.downloadHandler.data);
                var buffer = new BinaryBuffer(webRequest.downloadHandler.data);
                context.assetsCatalog.OnDeserialize(buffer);

                OperationDone();
            }

            protected override void OperationDone()
            {
                if (webRequest != null)
                {
                    webRequest.Dispose();
                    webRequest = null;
                }

                base.OperationDone();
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