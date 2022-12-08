using System;
using System.Collections;
using UnityEngine.Networking;

namespace Framework.Core
{
    internal partial class AssetLoader
    {
        public class PostDownloadOperation : AssetOperation
        {
            private readonly string[] deleteAssets;
            
            internal PostDownloadOperation(AssetLoader assetLoader, string[] deleteAssets) : base(assetLoader)
            {
                this.deleteAssets = deleteAssets;
            }

            public override IEnumerator Run()
            {
                var isDeleteAssetsManifest = deleteAssets != null && Array.Exists(deleteAssets, a => a == AssetsManifest.AssetsManifestName);

                assetLoader.DeleteDownloadAssets(deleteAssets);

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