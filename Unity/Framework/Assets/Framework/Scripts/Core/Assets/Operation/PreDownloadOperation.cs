namespace Framework.Core
{
    internal partial class AssetLoader
    {
        public class PreDownloadOperation : AssetOperation
        {
            private string[] deleteAssets;
            
            internal PreDownloadOperation(AssetLoader assetLoader, string[] deleteAssets) : base(assetLoader)
            {
                
            }
        }
    }
}