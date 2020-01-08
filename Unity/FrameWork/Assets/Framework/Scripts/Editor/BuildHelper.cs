using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using CompressionLevel = System.IO.Compression.CompressionLevel;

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
        Zip.CompressDirectories(new [] {PathHelper.Editor_AssetBundlePath, PathHelper.Editor_AppConfigPath}, PathHelper.AssetsZipPath);
    }
    
    public static void BuildAssetBundle() {
        XlsxHelper.ParseXlsx();
        SetAssetBundleName(GetAllRecordFiles());
        BuildTarget target = EditorUserBuildSettings.activeBuildTarget;
        string assetBundleTargetPath = Path.Combine(PathHelper.Editor_AssetBundleRootPath, target.ToString());
        if (DoBuildAssetBundle(target, assetBundleTargetPath)) {
            CopyAssetBundle(assetBundleTargetPath, PathHelper.Editor_AssetBundlePath, target);
            ComputeAssetBundleMD5File(PathHelper.Editor_AssetBundlePath);
        }
    }

    private static void SetAssetBundleName(string[] files) {
        RemoveAllAssetBundleNames();

        int fileCount = files.Length;
        BinaryBuffer buffer = new BinaryBuffer();
        Regex regex = new Regex(@"(?<=Resources/).+(?=\.)");
        for (int i = 0; i < fileCount; i++) {
            var file = files[i];
            var importer = AssetImporter.GetAtPath(file);
            if (importer == null) {
                continue;
            }
            
            string path = regex.Match(file).Value;
            string assetBundleName = PathHelper.Editor_GetAssetBundleName(path);
            importer.assetBundleName = assetBundleName;
            
            buffer.Write(path);
            buffer.Write(assetBundleName);
            buffer.Write(Path.GetFileName(path));
            
            EditorUtility.DisplayProgressBar("Set AssetBundle Name", file, i * 1.0f / fileCount);
        }

        string recorderFilePath = PathHelper.Editor_AssetBundleRecorderFilePath;
        IOHelper.WriteAllBytes(recorderFilePath, buffer.buffer, buffer.count);
        
        AssetDatabase.Refresh();
        AssetImporter.GetAtPath(recorderFilePath).assetBundleName = PathHelper.AssetBundleRecorderAssetBundleName;
        
        EditorUtility.ClearProgressBar();
    }

    private static bool DoBuildAssetBundle(BuildTarget target, string assetBundleTargetPath) {
        RemoveUnusedAssetBundleFiles(assetBundleTargetPath, AssetDatabase.GetAllAssetBundleNames());
        
        Directory.CreateDirectory(assetBundleTargetPath);
        var manifest = BuildPipeline.BuildAssetBundles(assetBundleTargetPath, BuildAssetBundleOptions.ChunkBasedCompression, target);
        
        RemoveAllAssetBundleNames();

        return manifest != null;
    }

    private static void RemoveAllAssetBundleNames() {
        string[] names = AssetDatabase.GetAllAssetBundleNames();
        foreach (var name in names) {
            AssetDatabase.RemoveAssetBundleName(name, true);
        }
    }

    private static void RemoveUnusedAssetBundleFiles(string currentPath, string[] names) {
        if (!Directory.Exists(currentPath)) {
            return;
        }
        
        string[] entries = Directory.GetFileSystemEntries(currentPath);
        foreach (var entry in entries) {
            if (File.Exists(entry)) {
                string assetBundleName = Path.GetFileNameWithoutExtension(entry);
                if (!names.Contains(assetBundleName)) {
                    File.Delete(entry);
                }
            }
            else {
                RemoveUnusedAssetBundleFiles(entry, names);
            }
        }
        
        IOHelper.DeleteDirectoryIfEmpty(currentPath);
    }

    private static string[] GetAllRecordFiles() {
        List<string> allFiles = new List<string>();
        string[] files = Directory.GetFiles(PathHelper.Editor_ResourcePath, "*", SearchOption.AllDirectories);
        foreach (var file in files) {
            if (AssetBundleFilter.ValidAssetBundle(file)) {
                allFiles.Add(file.Replace('\\', '/'));
            }
        }
        
        return allFiles.ToArray();
    }

    private static void CopyAssetBundle(string from, string to, BuildTarget target) {
        IOHelper.SafeDelete(to);
        //IOHelper.CopyDirectory(from, to, @"^((?!.manifest$).)*$");
        IOHelper.CopyDirectory(from, to, str => !str.EndsWith(".manifest"));
            
        string manifestPath = Path.Combine(to, target.ToString());
        IOHelper.MoveFile(manifestPath, PathHelper.Editor_AssetBundleManifestPath);
    }

    private static void ComputeAssetBundleMD5File(string path) {
        string[] files = Directory.GetFiles(path, "*", SearchOption.AllDirectories);
        BinaryBuffer buffer = new BinaryBuffer();
        foreach (var file in files) {
            byte[] bytes = File.ReadAllBytes(file);

            buffer.Write(file.Substring(path.Length + 1));
            buffer.Write(MD5.Value(bytes));
            buffer.Write(bytes.Length);
        }
        
        IOHelper.WriteAllBytes(PathHelper.Editor_AssetBundleMD5FilePath, buffer.buffer, buffer.count);
    }

    [MenuItem("Tools/Assets/Up Load Assets")]
    public static void UploadAssetBundle() {
        UpdateAppVersion();
        
        IOHelper.SafeDelete(PathHelper.Editor_AppConfigServerPath);
        IOHelper.CopyDirectory(PathHelper.Editor_AppConfigPath, PathHelper.Editor_AppConfigServerPath);
        
        IOHelper.SafeDelete(PathHelper.Editor_AssetBundleServerPath);
        IOHelper.CopyDirectory(PathHelper.Editor_AssetBundlePath, PathHelper.Editor_AssetBundleServerPath);
    }

    private static void UpdateAppVersion() {
        int version = 1;
        if (File.Exists(PathHelper.Editor_AppVersionFilePath)) {
            string file = File.ReadAllText(PathHelper.Editor_AppVersionFilePath);
            version = int.Parse(file.Split(':')[1]);
        }
        
        string versionData = "Version:" + version;
        File.WriteAllText(PathHelper.Editor_AppVersionFilePath, versionData);
    }
}