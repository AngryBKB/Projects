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
        public static void BuildAssetBundle(BuildTarget target)
        {
            var settings = AssetSettings.GetDefault();
            settings.InitEditorGroup();
            var assetInfos = new Dictionary<string, AssetBuildInfo>();
            foreach (var group in settings.groups)
            {
                group.PackAssets(settings, assetInfos);
            }

            var assetBuilds = new Dictionary<string, AssetBundleBuild>();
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
            
            var manifest = BuildAssetBundlePipeline(settings, assetBuilds.Values.ToArray(), target);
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
        
        private static AssetBundleManifest BuildAssetBundlePipeline(AssetSettings settings, AssetBundleBuild[] builds, BuildTarget target)
        {
            Directory.CreateDirectory(settings.evaluatedBuildPath);

            //BuildPipeline.SetAssetBundleEncryptKey("0123456789abcdef");
            var manifest = BuildPipeline.BuildAssetBundles(settings.evaluatedBuildPath, builds, settings.assetBundleOptions, target);
            return manifest;
        }
        
        private static void SaveAssetsManifest(AssetSettings settings, IEnumerable<AssetBundleBuild> builds, AssetBundleManifest manifest, int count)
        {
            var assetsManifest = new AssetsManifest();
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
            
            var buffer = new BinaryBuffer();
            assetsManifest.OnSerialize(buffer);
            IOUtility.WriteAllBytes($"{settings.evaluatedBuildPath}/{AssetsManifest.AssetsManifestName}", buffer);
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
            RemoveUnusedFiles(loadPath, usedFiles.ToArray());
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

        public static void ClearHotAssetBundle()
        {
            IOUtility.ClearDirectory(PathUtility.EditorServerHotPath);
        }

        public static void GenHotAssetBundle()
        {
            var settings = AssetSettings.GetDefault();
            var localPath = StringEvaluator.Evaluate(settings.evaluatedLoadPath);
            var hotPath = PathUtility.EditorServerHotPath;
            var hotContentPath = PathUtility.EditorServerHotContentsPath;
            var buildPath = settings.evaluatedBuildPath;
            var md5Path = $"{hotPath}/{PathUtility.AssetBundleMD5Name}";

            IOUtility.ClearDirectory(PathUtility.EditorServerHotPath);
            Directory.CreateDirectory(hotPath);
            Directory.CreateDirectory(hotContentPath);

            bool Predicate(string file) => file.IsNotManifestFile();
            string Selector(string file, int length) => file.AltDirStyle().Substring(length);
            var oldFiles = IOUtility.GetFiles(localPath, predicate: Predicate, selector: file => Selector(file, localPath.Length + 1));
            var newFiles = IOUtility.GetFiles(buildPath, predicate: Predicate, selector: file => Selector(file, buildPath.Length + 1));
            
            foreach (var file in newFiles)
            {
                if (!oldFiles.Contains(file) || MD5.ValueFromFile($"{buildPath}/{file}") != MD5.ValueFromFile($"{localPath}/{file}"))
                {
                    IOUtility.CopyFile($"{buildPath}/{file}", $"{hotContentPath}/{file}");
                }
            }
            
            var buffer = ComputeMD5File(hotContentPath);
            if (buffer.CanRead())
            {
                IOUtility.WriteAllBytes(md5Path, buffer);
            }
        }
        
        private static BinaryBuffer ComputeMD5File(string path)
        {
            var files = IOUtility.GetFiles(path, predicate: file => file.IsNotManifestFile(), selector: file => file.AltDirStyle());
            var subLength = path.Length + 1;
            var buffer = new BinaryBuffer();
            foreach (var file in files)
            {
                var bytes = IOUtility.ReadAllBytes(file);
                buffer.Write(file.Substring(subLength));
                buffer.Write(MD5.Value(bytes));
                buffer.Write(bytes.Length);
            }

            buffer.position = 0;
            return buffer;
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

        private static string AssetBundleNameWithVariant(string name, string variant)
        {
            return string.IsNullOrEmpty(variant) ? name : $"{name}.{variant}";
        }
    }
}