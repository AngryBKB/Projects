using System.Collections;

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

            public virtual IEnumerator Run()
            {
                yield break;
            }

            protected virtual void OperationDone()
            {
                isDone = true;
                InvokeComplete();
            }

            public virtual void Dispose()
            {
            }

            public class Context
            {
                public readonly AssetLoader loader;
                public AssetsCatalog assetsCatalog;
                public AssetCatalog[] assetCatalogs;
                public int downloadedBytes;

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