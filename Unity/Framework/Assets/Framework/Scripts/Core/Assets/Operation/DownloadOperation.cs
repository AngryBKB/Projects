using System.Collections;

namespace Framework.Core
{
    internal abstract partial class AssetLoader
    {
        public class DownloadOperation : AssetOperation
        {
            private AssetsCatalog assetsCatalog;
            
            internal DownloadOperation(AssetLoader assetLoader, AssetsCatalog assetsCatalog) : base(assetLoader)
            {
                this.assetsCatalog = assetsCatalog;
            }

            public override IEnumerator Run()
            {
                return base.Run();
            }
        }
    }
}