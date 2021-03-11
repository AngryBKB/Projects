using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using Framework.Core;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace Framework.Editor
{
    public class BuildHelper
    {
//        public static void Build(BuildTarget target, string outputPath)
//        {
//            if (EditorUserBuildSettings.activeBuildTarget != target)
//            {
//                if (!EditorUtility.DisplayDialog("转换平台", "当前平台与目标平台不一致，是否转换？", "确认", "取消")
//                    || !EditorUserBuildSettings.SwitchActiveBuildTarget(BuildPipeline.GetBuildTargetGroup(target),
//                        target))
//                {
//                    return;
//                }
//            }
//
//            //BuildAssets();
//            BuildAssetBundle(target);
//            BuildPipeline.BuildPlayer(new string[] { }, outputPath, target, BuildOptions.None);
//        }
//
//        public static void BuildAssets()
//        {
//            BuildAssetBundle();
//            IOUtility.SafeDelete(PathUtility.AssetsZipPath);
//            Zip.CompressDirectory(PathUtility.EditorAssetBundlePath, PathUtility.AssetsZipPath);
//        }

        public static void SetAssetBundleLabel()
        {
            var entries = Directory.GetFileSystemEntries(PathUtility.EditorResourcePath, "*", SearchOption.AllDirectories).Select(entry => entry.AltDirStyle());
            foreach (var entry in entries)
            {
                var obj = AssetDatabase.LoadMainAssetAtPath(entry);
                if (obj == null)
                {
                    continue;
                }

                AssetDatabase.ClearLabels(obj);
            }
            
            var labelSetting = AssetDatabase.LoadAssetAtPath<AssetLabelSetting>(PathUtility.AssetLabelSettingFile);
            if (labelSetting == null)
            {
                return;
            }
            
            foreach (var setting in labelSetting.Settings)
            {
                var obj = AssetDatabase.LoadMainAssetAtPath(setting.path);
                if (obj == null)
                {
                    continue;
                }
                
                AssetDatabase.SetLabels(obj, new []{setting.label.ToString()});
            }
        }

        public static void BuildAssetBundle(BuildTarget target)
        {
            ExcelHelper.ParseExcels();

            AssetBuildsHelper.Init();
            var builds = AssetBuildsHelper.GetAssetBundleBuilds();
            var outputPath = PathUtility.EditorBuildAssetBundlePath;
            if (!DoBuildAssetBundle(outputPath, builds.Values.ToArray(), target, out var manifest))
            {
                return;
            }

            RecordAssets(outputPath, builds.Values, manifest);

            var assetBundleNames = Array.ConvertAll(builds.ToArray(), build => PathUtility.AssetBundleNameWithVariant(build.Key, build.Value.assetBundleVariant));
            ArrayUtility.Add(ref assetBundleNames, PathUtility.AssetBundleRecorderName);

            RemoveUnusedAssetBundleFiles(outputPath, assetBundleNames);
            RemoveUnusedAssetBundleFiles(PathUtility.LocalAssetBundlePath, assetBundleNames);
            
            IOUtility.CopyDirectory(outputPath, PathUtility.LocalAssetBundlePath, file => file.IsNotManifestFile());

            WriteAssetsLog(builds);
        }

        private static void RecordAssets(string path, IEnumerable<AssetBundleBuild> builds, AssetBundleManifest manifest)
        {
            var recorder = new BinaryBuffer();
            var count = 0;
            recorder.Write(count);

            var length = PathUtility.EditorResourcePath.Length + 1;
            foreach (var build in builds)
            {
                foreach (var asset in build.assetNames)
                {
                    recorder.Write(asset.Substring(length, asset.Length - Path.GetExtension(asset).Length - length));
                    recorder.Write(asset);

                    var assetBundleName = PathUtility.AssetBundleNameWithVariant(build.assetBundleName, build.assetBundleVariant);
                    var assetBundleNames = new List<string> {assetBundleName};
                    assetBundleNames.AddRange(manifest.GetAllDependencies(assetBundleName));
                    recorder.Write(assetBundleNames.ToArray());

                    ++count;
                }
            }

            recorder.position = 0;
            recorder.Write(count);

            recorder.Xor(PathUtility.RecorderKey);
            IOUtility.WriteAllBytes($"{path}/{PathUtility.AssetBundleRecorderName}", recorder);
        }

        private static bool DoBuildAssetBundle(string outputPath, AssetBundleBuild[] builds, BuildTarget target, out AssetBundleManifest manifest)
        {
            Directory.CreateDirectory(outputPath);

            //BuildPipeline.SetAssetBundleEncryptKey("0123456789abcdef");
            manifest = BuildPipeline.BuildAssetBundles(outputPath, builds, BuildAssetBundleOptions.ChunkBasedCompression, target);
            return manifest != null;
        }

        private static void RemoveUnusedAssetBundleFiles(string path, string[] assetBundleNames, int pathLength = 0)
        {
            if (!Directory.Exists(path))
            {
                return;
            }

            if (pathLength == 0)
            {
                pathLength = path.Length;
            }

            var entries = Directory.GetFileSystemEntries(path).Select(entry => entry.AltDirStyle());
            foreach (var entry in entries)
            {
                if (File.Exists(entry))
                {
                    var fileName = entry.Substring(pathLength + 1);
                    if (fileName.IsMetaFile())
                    {
                        fileName = fileName.Remove(fileName.Length - PathUtility.MetaExt.Length);
                    }

                    if (fileName.IsManifestFile())
                    {
                        fileName = fileName.Remove(fileName.Length - PathUtility.ManifestExt.Length);
                    }

                    if (Array.Exists(assetBundleNames, name => name == fileName || name.StartsWith(fileName + '/')))
                    {
                        continue;
                    }

                    File.Delete(entry);
                    Debug.LogWarning($"[BuildHelper:RemoveUnusedAssetBundleFiles] remove unused asset bundle file({entry})");
                }
                else
                {
                    RemoveUnusedAssetBundleFiles(entry, assetBundleNames, pathLength);
                }
            }

            IOUtility.DeleteDirectoryIfEmpty(path);
        }

        public static void UploadAssetBundle()
        {
            IOUtility.ClearDirectory(PathUtility.EditorServerAssetBundlePath);
            IOUtility.CopyDirectory(PathUtility.EditorBuildAssetBundlePath, PathUtility.EditorServerAssetBundlePath, file => file.IsNotManifestFile());

            IOUtility.ClearDirectory(PathUtility.EditorServerHotAssetBundlePath);
        }

        public static void GenHotAssetBundle()
        {
            var serverPath = PathUtility.EditorServerAssetBundlePath;
            var hotPath = PathUtility.EditorServerHotAssetBundlePath;
            var buildPath = PathUtility.EditorBuildAssetBundlePath;

            bool Predicate(string file) => file.IsNotManifestFile();
            string Selector(string file, int length) => file.AltDirStyle().Substring(length);
            var oldFiles = IOUtility.GetFiles(serverPath, predicate: Predicate, selector: file => Selector(file, serverPath.Length + 1));
            var newFiles = IOUtility.GetFiles(buildPath, predicate: Predicate, selector: file => Selector(file, buildPath.Length + 1));

            if (Directory.Exists(hotPath))
            {
                IOUtility.ClearDirectory(hotPath);
            }
            else
            {
                Directory.CreateDirectory(hotPath);
            }
            
            foreach (var file in newFiles)
            {
                if (!oldFiles.Contains(file) || MD5.ValueFromFile($"{buildPath}/{file}") != MD5.ValueFromFile($"{serverPath}/{file}"))
                {
                    IOUtility.CopyFile($"{buildPath}/{file}", $"{hotPath}/{file}");
                }
            }

            var buffer = PathUtility.ComputeMD5File(hotPath);
            IOUtility.WriteAllBytes($"{hotPath}/{PathUtility.AssetBundleMD5Name}", buffer);
        }

        private static void WriteAssetsLog(Dictionary<string, AssetBundleBuild> builds)
        {
            var builder = new StringBuilder();
            builder.AppendLine("AssetBundleName\tAssets");
            foreach (var build in builds.Values)
            {
                var line = PathUtility.AssetBundleNameWithVariant(build.assetBundleName, build.assetBundleVariant) + "\t";

                var length = PathUtility.EditorResourcePath.Length + 1;
                line = build.assetNames.Aggregate(line, (cur, nxt) => $"{cur}{nxt.Substring(length)}+").TrimEnd('+');
                builder.AppendLine(line);
            }

            IOUtility.WriteAllText(PathUtility.EditorAssetsLogFile, builder.ToString());
        }
    }
}