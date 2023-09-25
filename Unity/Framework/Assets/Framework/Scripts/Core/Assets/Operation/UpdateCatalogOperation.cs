using System;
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
                if (context.assetsCatalog.catalogs == null)
                {
                    OperationDone();
                    yield break;
                }

                var downloadPath = GameEntry.assets.GetAssetDownloadPath();
                var results = Directory.GetFiles(downloadPath, "*", SearchOption.AllDirectories);
                var files = new HashSet<string>(results.Length);
                foreach (var result in results)
                {
                    var name = result.Substring(downloadPath.Length + 1).AltDirStyle();
                    if (name == AssetsCatalog.AssetsCatalogName)
                    {
                        continue;
                    }

                    files.Add(name);
                }

                var deleteAssetList = new List<string>();
                foreach (var file in files)
                {
                    if (!Array.Exists(context.assetsCatalog.catalogs, c => c.name == file))
                    {
                        deleteAssetList.Add(file);
                    }
                }

                if (deleteAssetList.Count > 0)
                {
                    context.deleteAssets = deleteAssetList.ToArray();
                }

                var downloads = new List<AssetCatalog>();
                foreach (var catalog in context.assetsCatalog.catalogs)
                {
                    if (!files.Contains(catalog.name) || HashUtility.CRC32Value(new FileInfo($"{downloadPath}/{catalog.name}")) != catalog.hash)
                    {
                        downloads.Add(catalog);
                    }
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