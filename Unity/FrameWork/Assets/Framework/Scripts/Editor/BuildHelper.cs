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
                BuildAssetBundle();
                BuildPipeline.BuildPlayer(new string[] { }, outputPath, target, BuildOptions.None);
            }
        }
    
        // public static void BuildAssets() {
        //     BuildAssetBundle();
        //     IOUtility.SafeDelete(PathUtility.AssetsZipPath);
        //     Zip.CompressDirectory(PathUtility.EditorAssetBundlePath, PathUtility.AssetsZipPath);
        // }
    
        public static void BuildAssetBundle() {
            XlsxHelper.ParseXlsx();
            BuildTarget target = EditorUserBuildSettings.activeBuildTarget;
            string assetBundleTargetPath = Path.Combine(PathUtility.EditorAssetBundleRootPath, target.ToString());
            
            var builds = GetAssetBundleBuilds(PathUtility.EditorResourcePath, out var recorder);
            RemoveUnusedAssetBundleFiles(assetBundleTargetPath, builds.Keys.ToArray());
            
            IOUtility.WriteAllBytes(Path.Combine(assetBundleTargetPath, PathUtility.AssetBundleRecorderFile), recorder);
            if (DoBuildAssetBundle(builds.Values.ToArray(), target, assetBundleTargetPath)) {
                CopyAssetBundle(assetBundleTargetPath, PathUtility.EditorAssetBundlePath, target);
                ComputeAssetBundleMd5File(PathUtility.EditorAssetBundlePath);
                IOUtility.CopyDirectory(PathUtility.EditorAssetBundlePath, PathUtility.LocalAssetBundleRootPath);
            }
        }

        private static  Dictionary<string, AssetBundleBuild> GetAssetBundleBuilds(string path, out BinaryBuffer recorder) {
            var builds = new Dictionary<string, AssetBundleBuild>();
            GetAssetBundleBuilds(path, builds);

            recorder = new BinaryBuffer();
            foreach (var build in builds.Values) {
                foreach (var asset in build.assetNames) {
                    var length = PathUtility.EditorResourcePath.Length + 1;
                    recorder.Write(asset.Substring(length, asset.Length - Path.GetExtension(asset).Length - length));
                    recorder.Write(asset);

                    var assetBundleName = string.IsNullOrEmpty(build.assetBundleVariant) ? build.assetBundleName : $"{build.assetBundleName}.{build.assetBundleVariant}";
                    recorder.Write(assetBundleName);
                }
            }

            return builds;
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

        private static bool DoBuildAssetBundle(AssetBundleBuild[] builds, BuildTarget target, string assetBundleTargetPath) {
            Directory.CreateDirectory(assetBundleTargetPath);
            var manifest = BuildPipeline.BuildAssetBundles(assetBundleTargetPath, builds, BuildAssetBundleOptions.ChunkBasedCompression, target);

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
                    string assetBundleName = PathUtility.GetAssetBundleName(entry.Substring(basePathLength + 1));
                    if (!assetBundleNames.Contains(assetBundleName)) {
                        File.Delete(entry);
                        Debug.LogWarning($"[BuildHelper:RemoveUnusedAssetBundleFiles] remove unused asset bundle file({entry})");
                    }
                }
                else {
                    RemoveUnusedAssetBundleFiles(entry, assetBundleNames, basePathLength);
                }
            }
        
            IOUtility.DeleteDirectoryIfEmpty(currentPath);
        }

        private static void CopyAssetBundle(string from, string to, BuildTarget target) {
            IOUtility.SafeDelete(to);
            IOUtility.CopyDirectory(from, to, str => !str.EndsWith(".manifest"));
            
            var manifestPath = Path.Combine(to, target.ToString());
            IOUtility.MoveFile(manifestPath, PathUtility.EditorAssetBundleManifestPath);
        }

        private static void ComputeAssetBundleMd5File(string path) {
            var files = Directory.GetFiles(path, "*", SearchOption.AllDirectories).Select(file => file.Replace("\\", "/"));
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
        
            IOUtility.SafeDelete(PathUtility.EditorAssetBundleServerPath);
            IOUtility.CopyDirectory(PathUtility.EditorAssetBundlePath, PathUtility.EditorAssetBundleServerPath);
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