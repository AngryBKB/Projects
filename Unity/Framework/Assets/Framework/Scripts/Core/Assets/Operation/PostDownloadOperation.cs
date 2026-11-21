using System;
using System.Collections;

namespace Framework.Core
{
    public partial class AssetLoader
    {
        public class PostDownloadOperation : AssetOperation
        {
            internal PostDownloadOperation(Context context) : base(context)
            {
            }

            public override IEnumerator Run()
            {
                MoveFile(context);
                var isUpdateAssetsManifest = context.assetsCatalog.catalogs != null && Array.Exists(context.assetsCatalog.catalogs, catalog => catalog.name == AssetsManifest.AssetsManifestName);
                if (isUpdateAssetsManifest)
                {
                    yield return AssetsInitializeHelper.InitAssetsManifest(context.loader.assetsManifest, PathUtility.GetFileLoadPath(AssetsManifest.runtimeDownloadFile));
                }
                else
                {
                    yield return AssetsInitializeHelper.InitAssetsManifest(context.loader.assetsManifest, AssetsManifest.runtimeLoadFile);
                }
                
                var assetsCatalogPath = context.loader.GetAssetDownloadPath(AssetsCatalog.AssetsCatalogName);
                yield return AssetsInitializeHelper.InitAssetsCatalog(context.loader.assetsManifest, PathUtility.GetFileLoadPath(assetsCatalogPath));

                context.needRestart = !context.loader.CheckAssetsReference();
                OperationDone();
            }

            private static void MoveFile(Context context)
            {
                var catalogs = context.assetsCatalog.catalogs;
                if (catalogs != null)
                {
                    foreach (var catalog in catalogs)
                    {
                        IOUtility.MoveFile(context.loader.GetAssetDownloadTempPath(catalog.name), context.loader.GetAssetDownloadPath(catalog.name));
                    }
                }
                
                IOUtility.MoveFile(context.loader.GetAssetDownloadTempPath(AssetsCatalog.AssetsCatalogName), context.loader.GetAssetDownloadPath(AssetsCatalog.AssetsCatalogName));
            }

            public override void Dispose()
            {
                AssetsInitializeHelper.Dispose();
                base.Dispose();
            }
        }
    }
}