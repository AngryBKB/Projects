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
    public class BuildHelper
    {
        public static void BuildAssetBundle(BuildTarget target)
        {
            //ExcelHelper.ParseExcels();

            var builds = AssetBundleBuildsHelper.GetAssetBundleBuilds();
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

            var length = PathUtility.EditorContentPath.Length + 1;
            foreach (var build in builds)
            {
                foreach (var asset in build.assetNames)
                {
                    //recorder.Write(asset.Substring(length, asset.Length - Path.GetExtension(asset).Length - length));
                    recorder.Write(asset.Substring(length));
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

        private static void RemoveUnusedAssetBundleFiles(string path, string[] assetBundleNames)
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
                        if (Array.Exists(assetBundleNames, name => name.StartsWith($"{fileName}/")))
                        {
                            continue;
                        }
                    }

                    if (fileName.IsManifestFile())
                    {
                        fileName = fileName.Remove(fileName.Length - PathUtility.ManifestExt.Length);
                    }

                    if (Array.Exists(assetBundleNames, name => name == fileName))
                    {
                        continue;
                    }

                    File.Delete(entry);
                    Debug.LogWarning($"[BuildHelper:RemoveUnusedAssetBundleFiles] remove unused asset bundle file({entry})");
                }
                else
                {
                    IOUtility.DeleteDirectoryIfEmpty(entry);
                }
            }
        }

        public static void UploadAssetBundle()
        {
            IOUtility.ClearDirectory(PathUtility.EditorServerAssetBundlePath);
            IOUtility.CopyDirectory(PathUtility.EditorBuildAssetBundlePath, PathUtility.EditorServerAssetBundlePath, file => file.IsNotManifestFile());

            IOUtility.ClearDirectory(PathUtility.EditorServerHotPath);
        }

        public static void GenHotAssetBundle()
        {
            var serverPath = PathUtility.EditorServerAssetBundlePath;
            var hotPath = PathUtility.EditorServerHotPath;
            var hotContentPath = PathUtility.EditorServerHotContentsPath;
            var buildPath = PathUtility.EditorBuildAssetBundlePath;
            var md5Path = $"{hotPath}/{PathUtility.AssetBundleMD5Name}";

            IOUtility.ClearDirectory(PathUtility.EditorServerHotPath);
            Directory.CreateDirectory(hotPath);
            Directory.CreateDirectory(hotContentPath);

            bool Predicate(string file) => file.IsNotManifestFile();
            string Selector(string file, int length) => file.AltDirStyle().Substring(length);
            var oldFiles = IOUtility.GetFiles(serverPath, predicate: Predicate, selector: file => Selector(file, serverPath.Length + 1));
            var newFiles = IOUtility.GetFiles(buildPath, predicate: Predicate, selector: file => Selector(file, buildPath.Length + 1));
            
            foreach (var file in newFiles)
            {
                if (!oldFiles.Contains(file) || MD5.ValueFromFile($"{buildPath}/{file}") != MD5.ValueFromFile($"{serverPath}/{file}"))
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

        private static void WriteAssetsLog(Dictionary<string, AssetBundleBuild> builds)
        {
            var builder = new StringBuilder();
            builder.AppendLine("AssetBundleName\tAssets");
            foreach (var build in builds.Values)
            {
                var line = PathUtility.AssetBundleNameWithVariant(build.assetBundleName, build.assetBundleVariant) + "\t";

                var length = PathUtility.EditorContentPath.Length + 1;
                line = build.assetNames.Aggregate(line, (cur, nxt) => $"{cur}{nxt.Substring(length)}+").TrimEnd('+');
                builder.AppendLine(line);
            }

            IOUtility.WriteAllText(PathUtility.EditorAssetsLogFile, builder.ToString());
        }
    }
}