using System.Collections;

namespace Framework.Core
{
    public partial class AssetLoader
    {
        public class SaveCatalogOperation : AssetOperation
        {
            internal SaveCatalogOperation(Context context) : base(context)
            {
                
            }

            public override IEnumerator Run()
            {
                // var buffer = new BinaryBuffer();
                // context.assetsCatalog.OnSerialize(buffer);
                // IOUtility.WriteAllBytes(assetLoader.GetAssetDownloadPath(AssetsCatalog.AssetsCatalogName), buffer);
                IOUtility.MoveFile(context.loader.GetAssetDownloadPath(AssetsCatalog.AssetsCatalogTempName), context.loader.GetAssetDownloadPath(AssetsCatalog.AssetsCatalogName));
                OperationDone();
                return base.Run();
            }
        }
    }
}