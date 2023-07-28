using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using Framework.Core;
using System.Collections.Generic;

namespace Framework.Editor
{
    public static class BuildHelper
    {
        public static void BuildAssetBundle(BuildTarget target, bool force)
        {
            var settings = AssetSettings.GetDefault();
            settings.InitEditorGroup();
            var assetInfos = new Dictionary<string, AssetBuildInfo>(100);
            foreach (var group in settings.groups)
            {
                group.PackAssets(settings, assetInfos);
            }

            var assetBuilds = new Dictionary<string, AssetBundleBuild>(100);
            foreach (var info in assetInfos.Values)
            {
                if (!assetBuilds.TryGetValue(info.bundleName, out var build))
                {
                    build = new AssetBundleBuild
                    {
                        assetNames = Array.Empty<string>(),
                        assetBundleName = info.bundleName,
                        assetBundleVariant = settings.assetBundleVariant
                    };
                }

                ArrayUtility.Add(ref build.assetNames, info.path);
                assetBuilds[info.bundleName] = build;
            }
            
            var manifest = BuildAssetBundlePipeline(settings, assetBuilds.Values.ToArray(), target, force);
            if (manifest == null)
            {
                Debug.LogError("Build AssetBundle Failed");
                return;
            }

            SaveAssetsManifest(settings, assetBuilds.Values, manifest, assetBuilds.Count);
            
            var usedFiles = Array.ConvertAll(assetBuilds.ToArray(), build => AssetBundleNameWithVariant(build.Key, build.Value.assetBundleVariant));
            ArrayUtility.Add(ref usedFiles, AssetsManifest.AssetsManifestName);
            RemoveUnusedFiles(settings.evaluatedBuildPath, usedFiles);
            
            WriteAssetsBuildLog(settings, assetBuilds.Values);
            settings.Dispose();
        }
        
        private static AssetBundleManifest BuildAssetBundlePipeline(AssetSettings settings, AssetBundleBuild[] builds, BuildTarget target, bool force)
        {
            Directory.CreateDirectory(settings.evaluatedBuildPath);

            //BuildPipeline.SetAssetBundleEncryptKey("0123456789abcdef");
            var options = settings.assetBundleOptions;
            if (force)
            {
                options |= BuildAssetBundleOptions.ForceRebuildAssetBundle;
            }
            
            return BuildPipeline.BuildAssetBundles(settings.evaluatedBuildPath, builds, options, target);
        }
        
        private static void SaveAssetsManifest(AssetSettings settings, IEnumerable<AssetBundleBuild> builds, AssetBundleManifest manifest, int count)
        {
            var assetsManifest = new AssetsManifest();
            assetsManifest.SetVersion(settings.version);
            assetsManifest.SetDownloadUrl(settings.evaluatedDownloadUrl);
            assetsManifest.SetLoadPath(settings.evaluatedLoadPath);
            assetsManifest.SetDownloadPath(settings.evaluatedDownlaodPath);
            assetsManifest.Assets = new Dictionary<string, AssetManifest>(count);
            var subLength = string.IsNullOrEmpty(settings.rootPath) ? 0 : settings.rootPath.Length;
            foreach (var build in builds)
            {
                foreach (var assetName in build.assetNames)
                {
                    var assetBundleName = AssetBundleNameWithVariant(build.assetBundleName, build.assetBundleVariant);
                    var assetBundleNames = new List<string> {assetBundleName};
                    assetBundleNames.AddRange(manifest.GetAllDependencies(assetBundleName));
                    var assetManifest = new AssetManifest(assetName.Substring(subLength), assetName, assetBundleNames.ToArray());
                    assetsManifest.AddAssetManifest(assetManifest);
                }
            }
            
            var buffer = new BinaryBuffer(1024);
            assetsManifest.OnSerialize(buffer);
            IOUtility.WriteAllBytes($"{settings.evaluatedBuildPath}/{AssetsManifest.AssetsManifestName}", buffer);
        }
        
        private static void WriteAssetsBuildLog(AssetSettings settings, IEnumerable<AssetBundleBuild> builds)
        {
            var builder = new StringBuilder();
            builder.AppendLine("AssetBundleName\tAssets");
            var length = settings.rootPath.Length;
            foreach (var build in builds)
            {
                var line = AssetBundleNameWithVariant(build.assetBundleName, build.assetBundleVariant) + "\t";
                line = build.assetNames.Aggregate(line, (cur, nxt) => $"{cur}{nxt.Substring(length)}+").TrimEnd('+');
                builder.AppendLine(line);
            }

            IOUtility.WriteAllText(AssetSettings.AssetLogFile, builder.ToString());
        }

        public static void CopyAssetBundleToLoadPath()
        {
            var settings = AssetSettings.GetDefault();
            var bytes = IOUtility.ReadAllBytes($"{settings.evaluatedBuildPath}/{AssetsManifest.AssetsManifestName}");
            var assetsManifest = new AssetsManifest();
            assetsManifest.OnDeserialize(new BinaryBuffer(bytes));
            var assetBundleNames = new HashSet<string>();
            foreach (var asset in assetsManifest.Assets.Values)
            {
                foreach (var name in asset.assetBundleNames)
                {
                    assetBundleNames.Add(name);
                }
            }

            var usedFiles = assetBundleNames.ToArray();
            ArrayUtility.Add(ref usedFiles, AssetsManifest.AssetsManifestName);
            var loadPath = StringEvaluator.Evaluate(settings.evaluatedLoadPath);
            RemoveUnusedFiles(loadPath, usedFiles);
            IOUtility.CopyDirectory(settings.evaluatedBuildPath, loadPath, file => file.IsNotManifestFile());
        }
        
        private static void RemoveUnusedFiles(string path, string[] usedFiles)
        {
            if (!Directory.Exists(path))
            {
                return;
            }
            
            var entries = IOUtility.GetFileSystemEntries(path, searchOption: SearchOption.AllDirectories).OrderByDescending(item => item.Length).ToArray();
            foreach (var entry in entries)
            {
                if (File.Exists(entry))
                {
                    var fileName = entry.Substring(path.Length + 1);
                    if (fileName.IsMetaFile())
                    {
                        fileName = fileName.Remove(fileName.Length - PathUtility.MetaExt.Length);
                        var filePath = $"{fileName}/";
                        if (Array.Exists(usedFiles, name => name.StartsWith(filePath)))
                        {
                            continue;
                        }
                    }

                    if (fileName.IsManifestFile())
                    {
                        fileName = fileName.Remove(fileName.Length - PathUtility.ManifestExt.Length);
                    }

                    if (Array.Exists(usedFiles, name => name == fileName))
                    {
                        continue;
                    }

                    File.Delete(entry);
                    Debug.LogWarning($"remove unused file({entry})");
                }
                else
                {
                    IOUtility.DeleteDirectoryIfEmpty(entry);
                }
            }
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

        private static string AssetBundleNameWithVariant(string name, string variant)
        {
            return string.IsNullOrEmpty(variant) ? name : $"{name}.{variant}";
        }
    }
}