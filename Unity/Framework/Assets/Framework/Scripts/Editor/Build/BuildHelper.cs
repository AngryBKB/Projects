using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Framework.Core;
using Framework.Cryptography;
using Framework.Hash;
using Framework.Logger;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Framework.Editor
{
    public static class BuildHelper
    {
        public static void CopyAssetBundleToLoadPath(BuildTarget buildTarget)
        {
            var settings = BuildSettings.GetDefault().GetAssetSettings();
            var buildPath = settings.GetBuildAssetsPath(buildTarget);
            var bytes = IOUtility.ReadAllBytes(PathUtility.Combine(buildPath, AssetsManifest.AssetsManifestName));
            var assetsManifest = new AssetsManifest();
            using var holder = BinaryBufferPool.GetHolder(bytes);
            assetsManifest.OnDeserialize(holder.buffer);
            
            var bundleManifests = assetsManifest.GetBundleManifests();
            var count = bundleManifests.Count;
            var usedFiles = new string[count + 1];
            for (var i = 0; i < count; i++)
            {
                usedFiles[i] = bundleManifests[i].bundleName;
            }
            
            usedFiles[count] = AssetsManifest.AssetsManifestName;
            var loadPath = StringEvaluator.Evaluate(settings.GetLoadPath(buildTarget));
            RemoveBundleFiles(loadPath, usedFiles, settings.buildPipeline == BuildPipeline.Builtin);

            count = usedFiles.Length;
            for (var i = 0; i < count; i++)
            {
                var file = usedFiles[i];
                var fromPath = PathUtility.Combine(buildPath, file);
                var toPath = PathUtility.Combine(loadPath, file);

                var toFileInfo = new FileInfo(toPath);
                if (toFileInfo.Exists)
                {
                    var fromFileInfo = new FileInfo(fromPath);
                    if (toFileInfo.Length == fromFileInfo.Length && Crc32Utility.Value(toFileInfo) == Crc32Utility.Value(fromFileInfo))
                    {
                        continue;
                    }
                }

                IOUtility.CopyFile(fromPath, toPath);
            }
        }

        public static void ClearUpdatesAssetBundle(BuildTarget buildTarget)
        {
            var settings = BuildSettings.GetDefault().GetAssetSettings();
            IOUtility.ClearDirectory(settings.GetUpdatesPath(buildTarget));
        }

        public static void GenUpdatesAssetBundle(BuildTarget buildTarget)
        {
            var settings = BuildSettings.GetDefault().GetAssetSettings();
            var loadPath = StringEvaluator.Evaluate(settings.GetLoadPath(buildTarget));
            var buildPath = settings.GetBuildAssetsPath(buildTarget);
            var updatesPath = settings.GetUpdatesPath(buildTarget);

            IOUtility.ClearDirectory(updatesPath);

            var bytes = IOUtility.ReadAllBytes(PathUtility.Combine(buildPath, AssetsManifest.AssetsManifestName));
            using var holder = BinaryBufferPool.GetHolder(bytes);
            var binaryBuffer = holder.buffer;
            var assetsManifest = new AssetsManifest();
            assetsManifest.OnDeserialize(binaryBuffer);
            var sourceFiles = GetCompareAssetBundleFiles(assetsManifest);

            bytes = IOUtility.ReadAllBytes(PathUtility.Combine(loadPath, AssetsManifest.AssetsManifestName));
            binaryBuffer.CopyFrom(bytes);
            
            var assetsManifestCompare = new AssetsManifest();
            assetsManifestCompare.OnDeserialize(binaryBuffer);
            var compareFiles = GetCompareAssetBundleFiles(assetsManifest);
            
            binaryBuffer.Reset();

            var assetCatalogs = new List<AssetCatalog>(8);
            foreach (var file in sourceFiles)
            {
                var sourcePtah = PathUtility.Combine(buildPath, file);
                var sourceFile = new FileInfo(sourcePtah);
                var sourceHash = Crc32Utility.Value(sourceFile);
                if (Array.Exists(compareFiles, f => f == file) && sourceHash == Crc32Utility.Value(new FileInfo(PathUtility.Combine(loadPath, file))))
                {
                    continue;
                }

                IOUtility.CopyFile(sourcePtah, PathUtility.Combine(updatesPath, file));
                var id = assetsManifest.FindBundleId(file);
                assetCatalogs.Add(new AssetCatalog(id, file, sourceHash, (int)sourceFile.Length));
            }

            var assetsCatalog = new AssetsCatalog
            {
                version = settings.GetVersion(),
                catalogs = assetCatalogs.ToArray()
            };
            
            assetsCatalog.OnSerialize(binaryBuffer);
            IOUtility.WriteAllBytes(PathUtility.Combine(updatesPath, AssetsCatalog.AssetsCatalogName), binaryBuffer);

            var hash = Crc32Utility.RawValue(binaryBuffer.GetBuffer(), 0, binaryBuffer.GetCount());
            IOUtility.WriteAllBytes(PathUtility.Combine(updatesPath, AssetsCatalog.AssetsCatalogHashName), hash);
        }

        private static string[] GetCompareAssetBundleFiles(AssetsManifest manifest)
        {
            var bundleManifests = manifest.GetBundleManifests();
            var count = bundleManifests.Count;
            var files = new string[count + 1];
            for (var i = 0; i < count; i++)
            {
                files[i] = bundleManifests[i].bundleName;
            }

            files[count] = AssetsManifest.AssetsManifestName;
            return files;
        }

        public static void ClearWebUpdatesAssetBundle(BuildTarget buildTarget)
        {
            var settings = BuildSettings.GetDefault();
            IOUtility.ClearDirectory(settings.GetEditorWebUpdatesPath(buildTarget));
        }

        public static void UploadUpdatesAssetBundleToWeb(BuildTarget buildTarget)
        {
            var settings = BuildSettings.GetDefault();
            var updatesPath = settings.GetEditorWebUpdatesPath(buildTarget);
            IOUtility.ClearDirectory(updatesPath);

            IOUtility.CopyDirectory(settings.GetAssetSettings().GetUpdatesPath(buildTarget), updatesPath);
        }

        public static void HybridCLRGenerateAll(BuildTarget buildTarget)
        {
            EditorSceneManager.SaveOpenScenes();
            var settings = BuildSettings.GetDefault();
            var options = settings.GetBuildPlayerOptions(buildTarget);
            HybridCLRHelper.GenerateAll(options);
        }

        public static void BuildPlayer(BuildTarget buildTarget)
        {
            EditorSceneManager.SaveOpenScenes();
            
            var settings = BuildSettings.GetDefault();
            var options = settings.GetBuildPlayerOptions(buildTarget);
            HybridCLRHelper.GenerateAll(options);
            UnityEditor.BuildPipeline.BuildPlayer(options);

            var path = Path.GetDirectoryName(PathUtility.Combine(Environment.CurrentDirectory, options.locationPathName));
            Application.OpenURL(path);
        }
        
        public static void RemoveBundleFiles(string path, string[] exceptFiles, bool checkManifest = true)
        {
            if (!Directory.Exists(path))
            {
                return;
            }
            
            var entries = IOUtility.GetFileSystemEntries(path, searchOption: SearchOption.AllDirectories).OrderByDescending(item => item.Length);
            foreach (var entry in entries)
            {
                if (File.Exists(entry))
                {
                    var fileName = entry.Substring(path.Length + 1);
                    if (fileName.IsMetaFile())
                    {
                        fileName = fileName.Remove(fileName.Length - PathUtility.MetaExt.Length);
                        var filePath = $"{fileName}{Path.AltDirectorySeparatorChar}";
                        if (Array.Exists(exceptFiles, name => name.StartsWith(filePath)))
                        {
                            continue;
                        }
                    }

                    if (checkManifest && fileName.IsManifestFile())
                    {
                        fileName = fileName.Remove(fileName.Length - PathUtility.ManifestExt.Length);
                    }

                    if (Array.Exists(exceptFiles, name => name == fileName))
                    {
                        continue;
                    }

                    File.Delete(entry);
                    Log.WarningFormat("remove unused file({0})", entry);
                }
                else
                {
                    IOUtility.DeleteDirectoryIfEmpty(entry);
                }
            }
        }
    }
}