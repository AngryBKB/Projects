using System.Collections;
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
                    isDone = true;
                    InvokeComplete();
                    yield break;
                }
#endif
                
                webRequest = UnityWebRequest.Get($"{assetLoader.GetDownloadUrl()}/{AssetsCatalog.AssetsCatalogName}");
                yield return webRequest.SendWebRequest();

                if (webRequest.IsError())
                {
                    isError = true;
                    Debug.LogError(webRequest.error);
                }
                else
                {
                    var buffer = new BinaryBuffer(webRequest.downloadHandler.data);
                    assetsCatalog.OnDeserialize(buffer);
                }
                
                webRequest.Dispose();
                webRequest = null;
                
                isDone = true;
                InvokeComplete();
            }
        }
    }
}