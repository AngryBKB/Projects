using System.Collections;

namespace Framework.Core
{
    internal abstract partial class AssetLoader
    {
        public class AssetOperation : Operation
        {
            protected readonly AssetLoader assetLoader;

            internal AssetOperation(AssetLoader assetLoader)
            {
                this.assetLoader = assetLoader;
            }

            public virtual IEnumerator Run()
            {
                yield break;
            }

            public virtual void Dispose()
            {
                
            }
        }
    }
}