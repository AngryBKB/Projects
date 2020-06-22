using System.Collections.Generic;
using System.IO;
using System.Linq;
using Framework.Core;
using UnityEditor;
using UnityEngine;

namespace Framework.Editor {
    public class BuildHelper {
        public static void Build(BuildTarget target, string outputPath) {
            if (EditorUserBuildSettings.activeBuildTarget == target
                || EditorUserBuildSettings.SwitchActiveBuildTarget(BuildPipeline.GetBuildTargetGroup(target), target)) {
                //BuildAssets();
                BuildAssetBundle(target);
                BuildPipeline.BuildPlayer(new string[] { }, outputPath, target, BuildOptions.None);
            }
        }
    
        // public static void BuildAssets() {
        //     BuildAssetBundle();
        //     IOUtility.SafeDelete(PathUtility.AssetsZipPath);
        //     Zip.CompressDirectory(PathUtility.EditorAssetBundlePath, PathUtility.AssetsZipPath);
        // }
    
        public static void BuildAssetBundle(BuildTarget target) {
            XlsxHelper.ParseXlsx();

            var recorder = new BinaryBuffer();
            var builds = new Dictionary<string, AssetBundleBuild>();
            
            GetAssetBundleBuilds(PathUtility.EditorResourcePath, builds);
            RecordAssets(builds.Values, recorder);

            if (!DoBuildAssetBundle(builds.Values.ToArray(), target, PathUtility.EditorBuildAssetBundlePath, out var manifest)) {
                return;
            }

            RecordDependencies(manifest, recorder);
            
            IOUtility.WriteAllBytes(Path.Combine(PathUtility.EditorBuildAssetBundlePath, PathUtility.AssetBundleRecorderFile), recorder);

            var assetBundleNames = builds.Keys.ToArray();
            ArrayUtility.AddRange(ref assetBundleNames, new[] {PathUtility.AssetBundleRecorderFile});
            
            RemoveUnusedAssetBundleFiles(PathUtility.EditorBuildAssetBundlePath, assetBundleNames);
            RemoveUnusedAssetBundleFiles(PathUtility.LocalAssetBundlePath, assetBundleNames);
//            RemoveUnusedAssetBundleFiles(PathUtility.EditorServerAssetBundlePath, assetBundleNames);
            
            ComputeAssetBundleMD5File(PathUtility.EditorBuildAssetBundlePath);
            IOUtility.CopyDirectory(PathUtility.EditorBuildAssetBundlePath, PathUtility.LocalAssetBundlePath, file => !file.EndsWith(".manifest"));
//            IOUtility.CopyDirectory(PathUtility.EditorBuildAssetBundlePath, PathUtility.EditorServerAssetBundlePath, file => !file.EndsWith(".manifest"));
        }

        private static void RecordAssets(IEnumerable<AssetBundleBuild> builds, BinaryBuffer recorder) {
            var count = 0;
            var pos1 = recorder.position;
            recorder.Write(count);
            
            var length = PathUtility.EditorResourcePath.Length + 1;
            foreach (var build in builds) {
                foreach (var asset in build.assetNames) {
                    recorder.Write(asset.Substring(length, asset.Length - Path.GetExtension(asset).Length - length));
                    recorder.Write(asset);

                    var assetBundleName = string.IsNullOrEmpty(build.assetBundleVariant) ? build.assetBundleName : $"{build.assetBundleName}.{build.assetBundleVariant}";
                    recorder.Write(assetBundleName);

                    ++count;
                }
            }

            var pos2 = recorder.position;
            recorder.position = pos1;
            recorder.Write(count);
            recorder.position = pos2;
        }

        private static void RecordDependencies(AssetBundleManifest manifest, BinaryBuffer recorder) {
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
        }

        private static void GetAssetBundleBuilds(string path, Dictionary<string, AssetBundleBuild> builds, string label = "", string assetBundleName = "") {
            if (File.Exists(path)) {
                var obj = AssetDatabase.LoadMainAssetAtPath(path);
                if (obj != null && !AssetDatabase.GetLabels(obj).Contains(PathUtility.EditorOnly)) {
                    BuildFile(path, builds, assetBundleName);
                }
            }
            else {
                var entries = Directory.GetFileSystemEntries(path).Select(entry => entry.Replace('\\', '/'));
                foreach (var entry in entries) {
                    var obj = AssetDatabase.LoadMainAssetAtPath(entry);
                    if (obj == null) {
                        continue;
                    }

                    var labels = AssetDatabase.GetLabels(obj);
                    if (labels.Contains(PathUtility.EditorOnly)) {
                        continue;
                    }

                    if (File.Exists(entry)) {
                        BuildFile(entry, builds, assetBundleName);
                    }
                    else {
                        string _label = "", _assetBundleName = assetBundleName;
                        if (labels.Contains(PathUtility.BuildFile) || labels.Contains(PathUtility.BuildEachFile)) {
                            _assetBundleName = "";
                        }
                        else if (label == PathUtility.BuildEachDirectory || labels.Contains(PathUtility.BuildDirectory)) {
                            _assetBundleName = PathUtility.GetAssetBundleName(entry, false);
                        }
                        else if (labels.Contains(PathUtility.BuildEachDirectory)) {
                            _assetBundleName = PathUtility.GetAssetBundleName(entry, false);
                            _label = PathUtility.BuildEachDirectory;
                        }

                        GetAssetBundleBuilds(entry, builds, _label, _assetBundleName);
                    }
                }
            }
        }

        private static void BuildFile(string path, Dictionary<string, AssetBundleBuild> builds, string assetBundleName = "") {
            if (string.IsNullOrEmpty(assetBundleName)) {
                assetBundleName = PathUtility.GetAssetBundleName(path);
            }
        
            if (builds.TryGetValue(assetBundleName, out var build)) {
                ArrayUtility.Add(ref build.assetNames, path);
            }
            else {
                build = new AssetBundleBuild {
                    assetBundleName = assetBundleName,
                    assetNames = new [] {path},
                    assetBundleVariant = PathUtility.AssetBundleVariant
                };
            }

            builds[assetBundleName] = build;
        }

        private static bool DoBuildAssetBundle(AssetBundleBuild[] builds, BuildTarget target, string assetBundleTargetPath, out AssetBundleManifest manifest) {
            Directory.CreateDirectory(assetBundleTargetPath);
            
            BuildPipeline.SetAssetBundleEncryptKey("0123456789abcdef");
            manifest = BuildPipeline.BuildAssetBundles(assetBundleTargetPath, builds, BuildAssetBundleOptions.ChunkBasedCompression | BuildAssetBundleOptions.EnableProtection, target);
            return manifest != null;
        }
    
        private static void RemoveUnusedAssetBundleFiles(string currentPath, string[] assetBundleNames, int basePathLength = 0) {
            if (!Directory.Exists(currentPath)) {
                return;
            }

            if (basePathLength == 0) {
                basePathLength = currentPath.Length;
            }
        
            var entries = Directory.GetFileSystemEntries(currentPath).Select(entry => entry.Replace('\\', '/'));
            foreach (var entry in entries) {
                if (File.Exists(entry)) {
                    if (Path.GetExtension(entry) == ".meta") {
                        continue;
                    }
                    
                    string assetBundleName = entry.Substring(basePathLength + 1, entry.Length - Path.GetExtension(entry).Length - basePathLength - 1);
                    if (!assetBundleNames.Contains(assetBundleName)) {
                        File.Delete(entry);

                        var metaFile = entry + ".meta";
                        if (File.Exists(metaFile)) {
                            File.Delete(metaFile);
                        }
                        
                        //Debug.LogWarning($"[BuildHelper:RemoveUnusedAssetBundleFiles] remove unused asset bundle file({entry})");
                    }
                }
                else {
                    RemoveUnusedAssetBundleFiles(entry, assetBundleNames, basePathLength);
                }
            }
        
            IOUtility.DeleteDirectoryIfEmpty(currentPath);
        }

        // private static void CopyAssetBundle(string from, string to) {
        //     IOUtility.SafeDelete(to);
        //     IOUtility.CopyDirectory(from, to, str => !str.EndsWith(".manifest"));
        // }

        private static void ComputeAssetBundleMD5File(string path) {
            var files = Directory.GetFiles(path, "*", SearchOption.AllDirectories).Where(file => !file.EndsWith(".manifest")).Select(file => file.Replace("\\", "/"));
            BinaryBuffer buffer = new BinaryBuffer();
            foreach (var file in files) {
                byte[] bytes = File.ReadAllBytes(file);

                buffer.Write(file.Substring(path.Length + 1));
                buffer.Write(MD5.Value(bytes));
                buffer.Write(bytes.Length);
            }
        
            IOUtility.WriteAllBytes(Path.Combine(path, PathUtility.AssetBundleMD5File), buffer);
        }
        
        public static void UploadAssetBundle() {
            //UpdateAppVersion();
        
            //IOUtility.SafeDelete(PathUtility.EditorAppConfigServerPath);
            //IOUtility.CopyDirectory(PathUtility.EditorAppConfigPath, PathUtility.EditorAppConfigServerPath);
        
            IOUtility.ClearDirectory(PathUtility.EditorServerAssetBundlePath);
            IOUtility.CopyDirectory(PathUtility.EditorBuildAssetBundlePath, PathUtility.EditorServerAssetBundlePath, file => !file.EndsWith(".manifest"));

            IOUtility.ClearDirectory(PathUtility.EditorServerHotAssetBundlePath);
            IOUtility.CopyFile($"{PathUtility.EditorServerAssetBundlePath}/{PathUtility.AssetBundleMD5File}", $"{PathUtility.EditorServerHotAssetBundlePath}/{PathUtility.AssetBundleMD5File}");
        }

        public static void GenHotAssetBundle() {
            IOUtility.ClearDirectory(PathUtility.EditorServerHotAssetBundlePath);
            
            var oldFiles = new List<string>();
            var buffer = new BinaryBuffer(IOUtility.ReadAllBytes($"{PathUtility.EditorServerAssetBundlePath}/{PathUtility.AssetBundleMD5File}"));
            while (buffer.CanRead()) {
                oldFiles.Add(buffer.ReadString());
                
                buffer.ReadString();
                buffer.ReadInt();
            }
        
            var newFiles = new List<string>();
            buffer = new BinaryBuffer(IOUtility.ReadAllBytes($"{PathUtility.EditorBuildAssetBundlePath}/{PathUtility.AssetBundleMD5File}"));
            while (buffer.CanRead()) {
                newFiles.Add(buffer.ReadString());
                
                buffer.ReadString();
                buffer.ReadInt();
            }
            
            foreach (var file in newFiles) {
                if (!oldFiles.Contains(file) 
                    || MD5.ValueFromFile($"{PathUtility.EditorBuildAssetBundlePath}/{file}") != MD5.ValueFromFile($"{PathUtility.EditorServerAssetBundlePath}/{file}")) {
                    IOUtility.CopyFile($"{PathUtility.EditorBuildAssetBundlePath}/{file}", $"{PathUtility.EditorServerHotAssetBundlePath}/{file}");
                }
            }

            IOUtility.CopyFile($"{PathUtility.EditorBuildAssetBundlePath}/{PathUtility.AssetBundleMD5File}", $"{PathUtility.EditorServerHotAssetBundlePath}/{PathUtility.AssetBundleMD5File}");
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
    }
}