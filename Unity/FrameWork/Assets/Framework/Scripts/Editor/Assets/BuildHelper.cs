using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Framework.Core;
using UnityEditor;
using UnityEngine;

namespace Framework.Editor {
    public class BuildHelper {
        public static void Build(BuildTarget target, string outputPath) {
            if (EditorUserBuildSettings.activeBuildTarget != target)
            {
                if (!EditorUtility.DisplayDialog("转换平台", "当前平台与目标平台不一致，是否转换？", "确认", "取消") 
                    || !EditorUserBuildSettings.SwitchActiveBuildTarget(BuildPipeline.GetBuildTargetGroup(target), target))
                {
                    return;
                }
            }

            //BuildAssets();
            BuildAssetBundle(target);
            BuildPipeline.BuildPlayer(new string[] { }, outputPath, target, BuildOptions.None);
        }
    
        // public static void BuildAssets() {
        //     BuildAssetBundle();
        //     IOUtility.SafeDelete(PathUtility.AssetsZipPath);
        //     Zip.CompressDirectory(PathUtility.EditorAssetBundlePath, PathUtility.AssetsZipPath);
        // }
    
        public static void BuildAssetBundle(BuildTarget target) {
            XlsxHelper.ParseXlsx();

            var builds = AssetBuildsHelper.GetAssetBundleBuilds(PathUtility.EditorResourcePath);

            var recorder = new BinaryBuffer();
            RecordAssets(builds.Values, ref recorder);

            var outputPath = PathUtility.EditorBuildAssetBundlePath;
            if (!DoBuildAssetBundle(builds.Values.ToArray(), target, outputPath, out var manifest)) {
                return;
            }

            RecordDependencies(outputPath, manifest, ref recorder);

            var assetBundleNames = Array.ConvertAll(builds.Keys.ToArray(), name => PathUtility.AssetBundleNameCombineVariant(name));
            ArrayUtility.Add(ref assetBundleNames, PathUtility.AssetBundleRecorderFile);

            RemoveUnusedAssetBundleFiles(outputPath, assetBundleNames);
            RemoveUnusedAssetBundleFiles(PathUtility.LocalAssetBundlePath, assetBundleNames);

            //PathUtility.ComputeAssetBundleMD5File(outputPath);
            IOUtility.CopyDirectory(outputPath, PathUtility.LocalAssetBundlePath, file => file.IsNotManifestFile());

            WriteAssetBuildLog(builds);
        }

        private static void RecordAssets(IEnumerable<AssetBundleBuild> builds, ref BinaryBuffer recorder) {
            var count = 0;
            var pos1 = recorder.position;
            recorder.Write(count);
            
            var length = PathUtility.EditorResourcePath.Length + 1;
            foreach (var build in builds) {
                foreach (var asset in build.assetNames) {
                    recorder.Write(asset.Substring(length, asset.Length - Path.GetExtension(asset).Length - length));
                    recorder.Write(asset);

                    var assetBundleName = PathUtility.AssetBundleNameCombineVariant(build.assetBundleName, build.assetBundleVariant);
                    recorder.Write(assetBundleName);

                    ++count;
                }
            }

            var pos2 = recorder.position;
            recorder.position = pos1;
            recorder.Write(count);
            recorder.position = pos2;
        }

        private static void RecordDependencies(string path, AssetBundleManifest manifest, ref BinaryBuffer recorder) {
            var pos1 = recorder.position;
            recorder.Write(0);
            
            var assetBundles = manifest.GetAllAssetBundles();
            foreach (var assetBundle in assetBundles) {
                recorder.Write(assetBundle);
                recorder.Write(manifest.GetDirectDependencies(assetBundle));
            }

            var pos2 = recorder.position;
            recorder.position = pos1;
            recorder.Write(assetBundles.Length);
            recorder.position = pos2;
            
            IOUtility.WriteAllBytes(Path.Combine(path, PathUtility.AssetBundleRecorderFile), recorder);
        }

        private static bool DoBuildAssetBundle(AssetBundleBuild[] builds, BuildTarget target, string assetBundleTargetPath, out AssetBundleManifest manifest) {
            Directory.CreateDirectory(assetBundleTargetPath);
            
            //BuildPipeline.SetAssetBundleEncryptKey("0123456789abcdef");
            manifest = BuildPipeline.BuildAssetBundles(assetBundleTargetPath, builds, BuildAssetBundleOptions.ChunkBasedCompression, target);
            return manifest != null;
        }
    
        private static void RemoveUnusedAssetBundleFiles(string currentPath, string[] assetBundleNames, int basePathLength = 0) {
            if (!Directory.Exists(currentPath)) {
                return;
            }

            if (basePathLength == 0) {
                basePathLength = currentPath.Length;
            }
        
            var entries = Directory.GetFileSystemEntries(currentPath).Select(entry => entry.AltDirStyle());
            foreach (var entry in entries) {
                if (File.Exists(entry))
                {
                    var fileName = entry.Substring(basePathLength + 1);
                    if (fileName.IsMetaFile())
                    {
                        fileName = fileName.Remove(fileName.Length - PathUtility.MetaExt.Length);
                    }
                    
                    if (fileName.IsManifestFile())
                    {
                        fileName = fileName.Remove(fileName.Length - PathUtility.ManifestExt.Length);
                    }
                    
                    if (!assetBundleNames.Contains(fileName)) {
                        File.Delete(entry);
                        //Debug.LogWarning($"[BuildHelper:RemoveUnusedAssetBundleFiles] remove unused asset bundle file({entry})");
                    }
                }
                else {
                    RemoveUnusedAssetBundleFiles(entry, assetBundleNames, basePathLength);
                }
            }
        
            IOUtility.DeleteDirectoryIfEmpty(currentPath);
        }

        public static void UploadAssetBundle() {
            IOUtility.ClearDirectory(PathUtility.EditorServerAssetBundlePath);
            IOUtility.CopyDirectory(PathUtility.EditorBuildAssetBundlePath, PathUtility.EditorServerAssetBundlePath, file => file.IsNotManifestFile());

            IOUtility.ClearDirectory(PathUtility.EditorServerHotAssetBundlePath);
            IOUtility.WriteAllBytes($"{PathUtility.EditorServerHotAssetBundlePath}/{PathUtility.AssetBundleMD5File}", new byte[0]);
        }

        public static void GenHotAssetBundle() {
            var assetBundlePath = PathUtility.EditorServerAssetBundlePath;
            var hotAssetBundlePath = PathUtility.EditorServerHotAssetBundlePath;
            var buildAssetBundlePath = PathUtility.EditorBuildAssetBundlePath;

            bool Predicate(string file) => file.IsNotManifestFile();
            string Selector(string file, int length) => file.AltDirStyle().Substring(length);
            var oldFiles = IOUtility.GetFiles(assetBundlePath, predicate: Predicate, selector: file => Selector(file, assetBundlePath.Length + 1));
            var newFiles = IOUtility.GetFiles(buildAssetBundlePath, predicate: Predicate, selector: file => Selector(file, buildAssetBundlePath.Length + 1));
            
            IOUtility.ClearDirectory(hotAssetBundlePath);
            foreach (var file in newFiles) {
                if (!oldFiles.Contains(file) || MD5.ValueFromFile($"{buildAssetBundlePath}/{file}") != MD5.ValueFromFile($"{assetBundlePath}/{file}")) {
                    IOUtility.CopyFile($"{buildAssetBundlePath}/{file}", $"{hotAssetBundlePath}/{file}");
                }
            }

            var buffer = PathUtility.ComputeMD5File(hotAssetBundlePath);
            IOUtility.WriteAllBytes($"{hotAssetBundlePath}/{PathUtility.AssetBundleMD5File}", buffer);
        }

        // private static void UpdateAppVersion() {
        //     int version = 1;
        //     if (File.Exists(PathUtility.EditorAppVersionFilePath)) {
        //         string file = File.ReadAllText(PathUtility.EditorAppVersionFilePath);
        //         version = int.Parse(file.Split(':')[1]);
        //     }
        //
        //     string versionData = "Version:" + version;
        //     File.WriteAllText(PathUtility.EditorAppVersionFilePath, versionData);
        //     Debug.Log(PathUtility.EditorAppVersionFilePath);
        // }

        private static void WriteAssetBuildLog(Dictionary<string, AssetBundleBuild> builds)
        {
            var builder = new StringBuilder();
            foreach (var build in builds.Values)
            {
                string line = PathUtility.AssetBundleNameCombineVariant(build.assetBundleName, build.assetBundleVariant) + "\t";
                foreach (var assetName in build.assetNames)
                {
                    line += assetName.Substring(PathUtility.EditorResourcePath.Length + 1) + "+";
                }

                line = line.TrimEnd('+');
                builder.AppendLine(line);
            }
            
            IOUtility.WriteAllText(PathUtility.EditorAssetBuildLogPath, builder.ToString());
        }
    }
}