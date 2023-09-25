using System;
using System.Collections;
using UnityEngine.Networking;

namespace Framework.Core
{
    public partial class AssetLoader
    {
        public class PostDownloadOperation : AssetOperation
        {

            internal PostDownloadOperation(AssetLoader assetLoader, Context context) : base(assetLoader, context)
            {
                
            }

            public override IEnumerator Run()
            {
                var isDeleteAssetsManifest = context.deleteAssets != null && Array.Exists(context.deleteAssets, a => a == AssetsManifest.AssetsManifestName);

                assetLoader.DeleteDownloadAssets(context.deleteAssets);

                if (isDeleteAssetsManifest)
                {
                    var request = UnityWebRequest.Get($"{assetLoader.GetAssetLoadPath()}/{AssetsManifest.AssetsManifestName}");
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
        }
    }
}