using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace Framework.Core
{
    internal partial class AssetLoader
    {
        public class UpdateCatalogOperation : AssetOperation
        {
            public AssetsCatalog assetsCatalog;
            public AssetCatalog[] downloadCatalogs;
            public string[] deleteAssets;

            public int downloadSize
            {
                get
                {
                    if (downloadCatalogs == null || downloadCatalogs.Length == 0)
                    {
                        return 0;
                    }
                    
                    var size = 0;
                    foreach (var catalog in downloadCatalogs)
                    {
                        size += catalog.size;
                    }
            
                    return size;
                }
            }
            
            internal UpdateCatalogOperation(AssetLoader assetLoader, AssetsCatalog assetsCatalog) : base(assetLoader)
            {
                this.assetsCatalog = assetsCatalog;
            }

            public override IEnumerator Run()
            {
                if (assetsCatalog.catalogs == null)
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
                    if (!Array.Exists(assetsCatalog.catalogs, c => c.name == file))
                    {
                        deleteAssetList.Add(file);
                    }
                }

                if (deleteAssetList.Count > 0)
                {
                    //assetLoader.DeleteDownloadAssets(deleteAssetList.ToArray());
                    deleteAssets = deleteAssetList.ToArray();
                }

                var downloads = new List<AssetCatalog>();
                foreach (var catalog in assetsCatalog.catalogs)
                {
                    if (files.Contains(catalog.name) && MD5.ValueFromFile($"{downloadPath}/{catalog.name}") == catalog.hash)
                    {
                        continue;
                    }

                    downloads.Add(catalog);
                }

                if (downloads.Count > 0)
                {
                    downloadCatalogs = downloads.ToArray();
                }

                OperationDone();
            }
        }
    }

}