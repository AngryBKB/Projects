namespace Framework.Core
{
    public class AssetOperation : Operation
    {
        protected readonly AssetLoader assetLoader;

        internal AssetOperation(AssetLoader assetLoader)
        {
            this.assetLoader = assetLoader;
        }
        
    }
}