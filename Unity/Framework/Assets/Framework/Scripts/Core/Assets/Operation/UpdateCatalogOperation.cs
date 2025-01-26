using System.Collections;
using System.Collections.Generic;
using System.IO;
using Framework.Cryptography;
using Framework.Hash;

namespace Framework.Core
{
    public partial class AssetLoader
    {
        public class UpdateCatalogOperation : AssetOperation
        {
            internal UpdateCatalogOperation(Context context) : base(context)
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

                var downloadPath = context.loader.GetAssetDownloadPath();

                var count = catalogs.Length;
                var downloads = new List<AssetCatalog>(count);
                for (var i = 0; i < count; i++)
                {
                    var catalog = catalogs[i];
                    var path = PathUtility.Combine(downloadPath, catalog.name);
                    var fileInfo = new FileInfo(path);
                    if (fileInfo.Exists && fileInfo.Length == catalog.size && Crc32Utility.Value(fileInfo) == catalog.hash)
                    {
                        continue;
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