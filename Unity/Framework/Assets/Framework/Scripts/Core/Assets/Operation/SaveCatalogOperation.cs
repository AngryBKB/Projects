using System.Collections;

namespace Framework.Core
{
    public partial class AssetLoader
    {
        public class SaveCatalogOperation : AssetOperation
        {
            internal SaveCatalogOperation(AssetLoader assetLoader, Context context) : base(assetLoader, context)
            {
                
            }

            public override IEnumerator Run()
            {
                // var buffer = new BinaryBuffer();
                // context.assetsCatalog.OnSerialize(buffer);
                // IOUtility.WriteAllBytes(assetLoader.GetAssetDownloadPath(AssetsCatalog.AssetsCatalogName), buffer);
                IOUtility.MoveFile(assetLoader.GetAssetDownloadPath(AssetsCatalog.AssetsCatalogTempName), assetLoader.GetAssetDownloadPath(AssetsCatalog.AssetsCatalogName));
                OperationDone();
                return base.Run();
            }
        }
    }
}