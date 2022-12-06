using System.Collections;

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
                assetLoader.DeleteDownloadAssets(deleteAssets);
                OperationDone();
                yield break;
            }
        }
    }
}