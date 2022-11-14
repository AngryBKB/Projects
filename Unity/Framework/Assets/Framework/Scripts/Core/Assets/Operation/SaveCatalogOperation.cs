using System.Collections;

namespace Framework.Core
{
    internal partial class AssetLoader
    {
        public class SaveCatalogOperation : AssetOperation
        {
            private AssetsCatalog catalog;
            
            internal SaveCatalogOperation(AssetLoader assetLoader, AssetsCatalog catalog) : base(assetLoader)
            {
                this.catalog = catalog;
            }

            public override IEnumerator Run()
            {
                var buffer = new BinaryBuffer();
                catalog.OnSerialize(buffer);
                IOUtility.WriteAllBytes(assetLoader.GetAssetDownloadPath(AssetsCatalog.AssetsCatalogName), buffer);
                isDone = true;
                InvokeComplete();
                return base.Run();
            }
        }
    }
}