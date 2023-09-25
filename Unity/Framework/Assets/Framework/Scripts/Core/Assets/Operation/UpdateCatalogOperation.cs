using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace Framework.Core
{
    public partial class AssetLoader
    {
        public class UpdateCatalogOperation : AssetOperation
        {
            internal UpdateCatalogOperation(AssetLoader assetLoader, Context context) : base(assetLoader, context)
            {
                
            }

            public override IEnumerator Run()
            {
                var catalogs = context.assetsCatalog.catalogs;
                if (catalogs == null)
                {
                    OperationDone();
                    yield break;
                }

                var downloadPath = assetLoader.GetAssetDownloadPath();

                var count = catalogs.Length;
                var downloads = new List<AssetCatalog>(count);
                for (var i = 0; i < count; i++)
                {
                    var catalog = catalogs[i];
                    var path = IOUtility.Combine(downloadPath, catalog.name);
                    if (File.Exists(path) )
                    {
                        var fileInfo = new FileInfo(path);
                        if (fileInfo.Length == catalog.size && HashUtility.CRC32Value(fileInfo) == catalog.hash)
                        {
                            continue;
                        }
                    }
                    
                    downloads.Add(catalog);
                }
                
                if (downloads.Count > 0)
                {
                    context.assetCatalogs = downloads.ToArray();
                }

                OperationDone();
            }
        }
    }
}