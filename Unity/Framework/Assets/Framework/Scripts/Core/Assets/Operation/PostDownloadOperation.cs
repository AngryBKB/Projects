namespace Framework.Core
{
    internal partial class AssetLoader
    {
        public class PostDownloadOperation : AssetOperation
        {
            private string[] deleteAssets;
            
            internal PostDownloadOperation(AssetLoader assetLoader, string[] deleteAssets) : base(assetLoader)
            {
                this.deleteAssets = deleteAssets;
            }
        }
    }
}