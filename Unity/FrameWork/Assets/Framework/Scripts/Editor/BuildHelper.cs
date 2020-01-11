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
                BuildAssets();
                BuildPipeline.BuildPlayer(new string[] { }, outputPath, target, BuildOptions.None);
            }
        }
    
        public static void BuildAssets() {
            BuildAssetBundle();
            IOHelper.SafeDelete(PathHelper.AssetsZipPath);
            Zip.CompressDirectories(new [] {PathHelper.EditorAssetBundlePath, PathHelper.EditorAppConfigPath}, PathHelper.AssetsZipPath);
        }
    
        public static void BuildAssetBundle() {
            XlsxHelper.ParseXlsx();
            var builds = GetAssetBundleBuilds(PathHelper.EditorResourcePath);
            BuildTarget target = EditorUserBuildSettings.activeBuildTarget;
            string assetBundleTargetPath = Path.Combine(PathHelper.EditorAssetBundleRootPath, target.ToString());
            RemoveUnusedAssetBundleFiles(assetBundleTargetPath, builds.Keys.ToArray());
            if (DoBuildAssetBundle(builds.Values.ToArray(), target, assetBundleTargetPath)) {
                CopyAssetBundle(assetBundleTargetPath, PathHelper.EditorAssetBundlePath, target);
                ComputeAssetBundleMd5File(PathHelper.EditorAssetBundlePath);
            }
        }

        private static  Dictionary<string, AssetBundleBuild> GetAssetBundleBuilds(string path) {
            var builds = new Dictionary<string, AssetBundleBuild>();
            GetAssetBundleBuilds(path, builds);

            var recorder = new BinaryBuffer();
            foreach (var build in builds.Values) {
                foreach (var asset in build.assetNames) {
                    var length = PathHelper.EditorResourcePath.Length + 1;
                    recorder.Write(asset.Substring(length, asset.Length - Path.GetExtension(asset).Length - length));
                    recorder.Write(asset);
                    recorder.Write(build.assetBundleName + "." + build.assetBundleVariant);
                    recorder.Write(AssetDatabase.GetMainAssetTypeAtPath(asset).ToString());
                }
            }

            IOHelper.WriteAllBytes(PathHelper.AssetBundleRecorderAssetName, recorder);
            AssetDatabase.Refresh();
        
            builds[PathHelper.AssetBundleRecorderAssetBundleName] = new AssetBundleBuild {
                assetNames = new []{PathHelper.AssetBundleRecorderAssetName},
                assetBundleName = PathHelper.AssetBundleRecorderAssetBundleName
            };
        
            return builds;
        }

        private static void GetAssetBundleBuilds(string path, Dictionary<string, AssetBundleBuild> builds, string label = "", string assetBundleName = "") {
            if (File.Exists(path)) {
                var obj = AssetDatabase.LoadMainAssetAtPath(path);
                if (obj != null && !AssetDatabase.GetLabels(obj).Contains(PathHelper.EditorOnly)) {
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
                    if (labels.Contains(PathHelper.EditorOnly)) {
                        continue;
                    }

                    if (File.Exists(entry)) {
                        BuildFile(entry, builds, assetBundleName);
                    }
                    else {
                        string _label = "", _assetBundleName = assetBundleName;
                        if (labels.Contains(PathHelper.BuildFile) || labels.Contains(PathHelper.BuildEachFile)) {
                            _assetBundleName = "";
                        }
                        else if (label == PathHelper.BuildEachDirectory || labels.Contains(PathHelper.BuildDirectory)) {
                            _assetBundleName = PathHelper.EditorGetAssetBundleName(entry, false);
                        }
                        else if (labels.Contains(PathHelper.BuildEachDirectory)) {
                            _assetBundleName = PathHelper.EditorGetAssetBundleName(entry, false);
                            _label = PathHelper.BuildEachDirectory;
                        }

                        GetAssetBundleBuilds(entry, builds, _label, _assetBundleName);
                    }
                }
            }
        }

        private static void BuildFile(string path, Dictionary<string, AssetBundleBuild> builds, string assetBundleName = "") {
            if (string.IsNullOrEmpty(assetBundleName)) {
                assetBundleName = PathHelper.EditorGetAssetBundleName(path);
            }
        
            if (builds.TryGetValue(assetBundleName, out var build)) {
                ArrayUtility.Add(ref build.assetNames, path);
            }
            else {
                build = new AssetBundleBuild {
                    assetBundleName = assetBundleName,
                    assetNames = new [] {path},
                    assetBundleVariant = PathHelper.AssetBundleVariant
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
                    string assetBundleName = PathHelper.EditorGetAssetBundleName(entry.Substring(basePathLength + 1));
                    if (!assetBundleNames.Contains(assetBundleName)) {
                        File.Delete(entry);
                        Debug.LogWarning($"[BuildHelper:RemoveUnusedAssetBundleFiles] remove unused asset bundle file({entry})");
                    }
                }
                else {
                    RemoveUnusedAssetBundleFiles(entry, assetBundleNames, basePathLength);
                }
            }
        
            IOHelper.DeleteDirectoryIfEmpty(currentPath);
        }

        private static void CopyAssetBundle(string from, string to, BuildTarget target) {
            IOHelper.SafeDelete(to);
            IOHelper.CopyDirectory(from, to, str => !str.EndsWith(".manifest"));
            
            var manifestPath = Path.Combine(to, target.ToString());
            IOHelper.MoveFile(manifestPath, PathHelper.EditorAssetBundleManifestPath);
        }

        private static void ComputeAssetBundleMd5File(string path) {
            string[] files = Directory.GetFiles(path, "*", SearchOption.AllDirectories);
            BinaryBuffer buffer = new BinaryBuffer();
            foreach (var file in files) {
                byte[] bytes = File.ReadAllBytes(file);

                buffer.Write(file.Substring(path.Length + 1));
                buffer.Write(MD5.Value(bytes));
                buffer.Write(bytes.Length);
            }
        
            IOHelper.WriteAllBytes(PathHelper.EditorAssetBundleMD5FilePath, buffer);
        }

        [MenuItem("Tools/Assets/Up Load Assets")]
        public static void UploadAssetBundle() {
            UpdateAppVersion();
        
            IOHelper.SafeDelete(PathHelper.EditorAppConfigServerPath);
            IOHelper.CopyDirectory(PathHelper.EditorAppConfigPath, PathHelper.EditorAppConfigServerPath);
        
            IOHelper.SafeDelete(PathHelper.EditorAssetBundleServerPath);
            IOHelper.CopyDirectory(PathHelper.EditorAssetBundlePath, PathHelper.EditorAssetBundleServerPath);
        }

        private static void UpdateAppVersion() {
            int version = 1;
            if (File.Exists(PathHelper.EditorAppVersionFilePath)) {
                string file = File.ReadAllText(PathHelper.EditorAppVersionFilePath);
                version = int.Parse(file.Split(':')[1]);
            }
        
            string versionData = "Version:" + version;
            File.WriteAllText(PathHelper.EditorAppVersionFilePath, versionData);
        }
    }
}