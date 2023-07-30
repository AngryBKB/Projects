using System.IO;
using System.Linq;
using UnityEditor;
using Framework.Core;
using System.Collections.Generic;

namespace Framework.Editor
{
    public static class BuildHelper
    {
        public static void CopyAssetBundleToLoadPath()
        {
            var settings = AssetSettings.GetDefault();
            var bytes = IOUtility.ReadAllBytes($"{settings.evaluatedBuildPath}/{AssetsManifest.AssetsManifestName}");
            var assetsManifest = new AssetsManifest();
            assetsManifest.OnDeserialize(new BinaryBuffer(bytes));
            var assetBundleNames = new HashSet<string>();
            foreach (var bundleManifest in assetsManifest.bundleManifests)
            {
                assetBundleNames.Add(bundleManifest.bundleName);
            }

            var usedFiles = assetBundleNames.ToArray();
            ArrayUtility.Add(ref usedFiles, AssetsManifest.AssetsManifestName);
            var loadPath = StringEvaluator.Evaluate(settings.evaluatedLoadPath);
            IOUtility.RemoveUnusedFiles(loadPath, usedFiles);
            IOUtility.CopyDirectory(settings.evaluatedBuildPath, loadPath);
        }

        public static void ClearUpdatesAssetBundle()
        {
            var settings = AssetSettings.GetDefault();
            IOUtility.ClearDirectory(settings.evaluatedUpdatesPath);
        }

        public static void GenUpdatesAssetBundle()
        {
            var settings = AssetSettings.GetDefault();
            var loadPath = StringEvaluator.Evaluate(settings.evaluatedLoadPath);
            var buildPath = settings.evaluatedBuildPath;
            var updatesPath = settings.evaluatedUpdatesPath;
            var catalogPath = $"{updatesPath}/{AssetsCatalog.AssetsCatalogName}";
            var catalogHashPath = $"{updatesPath}/{AssetsCatalog.AssetsCatalogHashName}";

            IOUtility.ClearDirectory(updatesPath);
            Directory.CreateDirectory(updatesPath);

            bool Predicate(string file) => file.IsNotManifestFile();
            string Selector(string file, int length) => file.AltDirStyle().Substring(length);
            var oldFiles = IOUtility.GetFiles(loadPath, predicate: Predicate, selector: file => Selector(file, loadPath.Length + 1));
            var newFiles = IOUtility.GetFiles(buildPath, predicate: Predicate, selector: file => Selector(file, buildPath.Length + 1));

            var buffer = new BinaryBuffer();
            var count = 0;
            buffer.Write(count);
            foreach (var file in newFiles)
            {
                var sourceFile = $"{buildPath}/{file}";
                var sourceBytes = IOUtility.ReadAllBytes(sourceFile);
                var sourceHash = HashUtility.CRC32Value(sourceBytes);
                if (oldFiles.Contains(file) && sourceHash == HashUtility.CRC32Value(new FileInfo($"{loadPath}/{file}")))
                {
                    continue;
                }
                
                IOUtility.CopyFile(sourceFile, $"{updatesPath}/{file}");
                buffer.Write(file);
                buffer.Write(sourceHash);
                buffer.Write(sourceBytes.Length);
                count += 1;
            }
            
            buffer.SetPosition(0);
            buffer.Write(count);
            IOUtility.WriteAllBytes(catalogPath, buffer);

            var hash = HashUtility.crc32.Value(buffer.GetBuffer(), 0, buffer.GetCount());
            IOUtility.WriteAllBytes(catalogHashPath, hash);
        }

        public static void ClearWebUpdatesAssetBundle()
        {
            var path = StringEvaluator.Evaluate(AssetSettings.EditorWebUpdatesPath);
            IOUtility.ClearDirectory(path);
        }

        public static void UploadUpdatesAssetBundleToWeb()
        {
            var updatesPath = StringEvaluator.Evaluate(AssetSettings.EditorWebUpdatesPath);
            IOUtility.ClearDirectory(updatesPath);

            var settings = AssetSettings.GetDefault();
            IOUtility.CopyDirectory(settings.evaluatedUpdatesPath, updatesPath);
        }
    }
}