using System.Collections;
using UnityEngine.Networking;

namespace Framework.Core
{
    internal abstract partial class AssetLoader
    {
        private AssetsCatalog catalog;
        
        public class CatalogOperation : AssetOperation
        {
            private UnityWebRequest webRequest;
            
            internal CatalogOperation(AssetLoader assetLoader) : base(assetLoader)
            {
            }

            public override IEnumerator Run()
            {
                webRequest = UnityWebRequest.Get(assetLoader.GetAssetDownloadPath());
                return base.Run();
            }
        }
    }
}