namespace Framework.Core
{
    public partial class AssetLoader
    {
        public abstract class AssetOperation : Operation
        {
            protected readonly Context context;

            internal AssetOperation(Context context)
            {
                this.context = context;
            }

            protected void OperationDone()
            {
                isDone = true;
                InvokeComplete();
            }

            protected void OperationDone(bool error)
            {
                isError = error;
                isDone = true;
                InvokeComplete();
            }

            public class Context
            {
                public readonly AssetLoader loader;
                public AssetsCatalog assetsCatalog;
                public AssetCatalog[] assetCatalogs;
                public int downloadedBytes;
                public bool needRestart;

                public Context(AssetLoader loader)
                {
                    this.loader = loader;
                }
                
                public int downloadSize
                {
                    get
                    {
                        if (assetCatalogs == null || assetCatalogs.Length == 0)
                        {
                            return 0;
                        }

                        var size = 0;
                        foreach (var catalog in assetCatalogs)
                        {
                            size += catalog.size;
                        }

                        return size;
                    }
                }
            }
        }
    }
}