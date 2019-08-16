using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using CompressionLevel = System.IO.Compression.CompressionLevel;

public class BuildEditor {
    [MenuItem("Tools/Package/Windows", priority = 1)]
    private static void BuildWindows() {
        if (Build(BuildTarget.StandaloneWindows64, PathHelper.Editor_WindowsPackagePath)) {
            Log.Debug("Build Windows Package Success!");
        }
    }
    
    [MenuItem("Tools/Package/Android", priority = 2)]
    private static void BuildAndroid() {
        if (Build(BuildTarget.Android, PathHelper.Editor_AndroidPackagePath)) {
            Log.Debug("Build Android Package Success!");
        }
    }
    
    [MenuItem("Tools/Package/iOS", priority = 3)]
    private static void BuildiOS() {
        if (Build(BuildTarget.iOS, PathHelper.Editor_iOSPackagePath)) {
            Log.Debug("Build iOS Package Success!");
        }
    }

    private static bool Build(BuildTarget target, string outputPath) {
        if (EditorUserBuildSettings.activeBuildTarget == target
            || EditorUserBuildSettings.SwitchActiveBuildTarget(BuildPipeline.GetBuildTargetGroup(target), target)) {
            EditorApplication.ExecuteMenuItem("Tools/Assets/Build Assets");
            BuildPipeline.BuildPlayer(new string[] { }, outputPath, target, BuildOptions.None);
            return true;
        }

        return false;
    }
    
    [MenuItem("Tools/Assets/Build Assets")]
    private static void Build() {
        EditorApplication.ExecuteMenuItem("Tools/Assets/Build AssetBundle");
        IOHelper.DeleteFile(PathHelper.AssetsZipPath);
        Zip.CompressDirectories(new [] {PathHelper.Editor_AssetBundlePath, PathHelper.Editor_AppConfigPath}, PathHelper.AssetsZipPath, CompressionLevel.Optimal, @"^((?!\.manifest$).)*$");
        GameManager.Instance.recompressAssetBundle = true;
        AssetDatabase.Refresh();
        Log.Debug("Build Assets Success!");
    }
    
    [MenuItem("Tools/Assets/Build AssetBundle")]
    private static void BuildBundle() {
        EditorApplication.ExecuteMenuItem("Tools/Xlsx/Parse Xlsx");

        string assetBundlePath = PathHelper.Editor_AssetBundleRootPath;
        SetAssetBundleName(GetAllRecordFiles());

        BuildTarget target = EditorUserBuildSettings.activeBuildTarget;
        string assetBundleTargetPath = Path.Combine(assetBundlePath, target.ToString());
        if (DoBuildAssetBundle(target, assetBundleTargetPath)) {
            CopyAssetBundle(assetBundleTargetPath, PathHelper.Editor_AssetBundlePath, target);
            ComputeAssetBundleFileMD5(PathHelper.Editor_AssetBundlePath);
            Log.Debug("Build AssetBundle Success!");
        }
        
        AssetDatabase.Refresh();
    }

    private static void SetAssetBundleName(string[] files) {
        RemoveAllAssetBundleNames();

        int fileCount = files.Length;
        BinaryBuffer buffer = new BinaryBuffer();
        Regex regex = new Regex(@"(?<=Resources/).+(?=\.)");
        for (int i = 0; i < fileCount; i++) {
            var file = files[i];
            string path = regex.Match(file).Value;
            string assetBundleName = PathHelper.Editor_GetAssetBundleName(path);
            AssetImporter.GetAtPath(file).assetBundleName = assetBundleName;
            EditorUtility.DisplayProgressBar("Set AssetBundle Name", file, i * 1.0f / fileCount);
            
            buffer.Write(path);
            buffer.Write(assetBundleName);
            buffer.Write(Path.GetFileName(path));
        }

        string recorderFilePath = PathHelper.Editor_AssetBundleRecorderFilePath;
        IOHelper.WriteAllBytes(recorderFilePath, buffer.buffer, buffer.count);
        
        AssetDatabase.Refresh();
        AssetImporter.GetAtPath(recorderFilePath).assetBundleName = PathHelper.AssetBundleRecorderAssetBundleName;
        
        EditorUtility.ClearProgressBar();
    }

    private static bool DoBuildAssetBundle(BuildTarget target, string assetBundleTargetPath) {
        Directory.CreateDirectory(assetBundleTargetPath);
        RemoveUnusedAssetBundleFiles(assetBundleTargetPath);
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

    private static void RemoveUnusedAssetBundleFiles(string path) {
        string[] names = AssetDatabase.GetAllAssetBundleNames();
        DoRemoveUnusedAssetBundleFiles(path, path, names);
    }

    private static void DoRemoveUnusedAssetBundleFiles(string currentPath, string basePath, string[] names) {
        string[] directories = Directory.GetDirectories(currentPath, "*", SearchOption.TopDirectoryOnly);
        foreach (var directory in directories) {
            DoRemoveUnusedAssetBundleFiles(directory, basePath, names);
        }
        
        string[] files = Directory.GetFiles(currentPath, "*", SearchOption.TopDirectoryOnly);
        foreach (var file in files) {
            string assetBundleName = file.Replace('\\', '/').Substring(basePath.Length + 1)
                .Replace(".manifest", "");
            if (!names.Contains(assetBundleName)) {
                File.Delete(file);
            }
        }
        
        IOHelper.DeleteDirectoryIfEmpty(currentPath);
    }

    private static string[] GetAllRecordFiles() {
        AssetBundleRecord record = AssetDatabase.LoadAssetAtPath<AssetBundleRecord>(PathHelper.Editor_RecordAssetBundlePath);
        HashSet<string> allFiles = new HashSet<string>();
        
        record.files.RemoveAll(str => !(str.Contains("Resources") && File.Exists(str)));
        record.directories.RemoveAll(str => !(str.Contains("Resources") && Directory.Exists(str)));

        foreach (var file in record.files) {
            if (!file.EndsWith(".meta") && !file.EndsWith(".cs")) {
                allFiles.Add(file);
            }
        }

        foreach (var directory in record.directories) {
            string[] files = Directory.GetFiles(directory, "*", SearchOption.AllDirectories);
            foreach (var file in files) {
                if (!file.EndsWith(".meta") && !file.EndsWith(".cs")) {
                    allFiles.Add(file.Replace('\\', '/'));
                }
            }
        }

        AssetDatabase.SaveAssets();
        Resources.UnloadAsset(record);
        return allFiles.ToArray();
    }

    private static void CopyAssetBundle(string from, string to, BuildTarget target) {
        IOHelper.DeleteDirectory(to, true);
        IOHelper.CopyDirectory(from, to, @"^((?!\.manifest$).)*$");
            
        string manifestPath = Path.Combine(to, target.ToString());
        IOHelper.MoveFile(manifestPath, PathHelper.Editor_AssetBundleManifestPath);
    }

    private static void ComputeAssetBundleFileMD5(string path) {
        FileInfo[] fileInfos = new DirectoryInfo(path).GetFiles("*", SearchOption.AllDirectories);

        BinaryBuffer binaryBuffer = new BinaryBuffer();
        foreach (var fileInfo in fileInfos) {
            string name = fileInfo.FullName.Substring(path.Length + 1).Replace('\\', '/');

            FileStream stream = File.Open(fileInfo.FullName, FileMode.Open);
            string md5 = MD5.Value(stream);

            int size = (int)stream.Length;

            binaryBuffer.Write(name);
            binaryBuffer.Write(md5);
            binaryBuffer.Write(size);
            
            stream.Close();
        }
        
        IOHelper.WriteAllBytes(PathHelper.Editor_AssetBundleMD5FilePath, binaryBuffer.buffer, binaryBuffer.count);
    }

    [MenuItem("Tools/Assets/Up Load Assets")]
    private static void UploadAssetBundle() {
        UpdateAppVersion();
        IOHelper.DeleteDirectory(PathHelper.Editor_AppConfigServerPath, true);
        IOHelper.CopyDirectory(PathHelper.Editor_AppConfigPath, PathHelper.Editor_AppConfigServerPath);
        
        IOHelper.DeleteDirectory(PathHelper.Editor_AssetBundleServerPath, true);
        IOHelper.CopyDirectory(PathHelper.Editor_AssetBundlePath, PathHelper.Editor_AssetBundleServerPath);
        
        Log.Debug("Upload AssetBundle Success!");
    }

    private static void UpdateAppVersion() {
        string versionData = "Version:" + (++GameManager.Instance.version);
        File.WriteAllText(PathHelper.Editor_AppVersionFilePath, versionData);
    }

    [MenuItem("Tools/Assets/Mark Directories")]
    private static void MarkDirectories() {
        string[] guids = Selection.assetGUIDs;
        if (guids.Length == 0) {
            return;
        }

        AssetBundleRecord record = AssetDatabase.LoadAssetAtPath<AssetBundleRecord>(PathHelper.Editor_RecordAssetBundlePath);
        List<string> recordedDirs = record.directories;
        List<string> recordedFils = record.files;
        
        foreach (var guid in guids) {
            string path = AssetDatabase.GUIDToAssetPath(guid).Replace('\\', '/');
            if (!Directory.Exists(path)) {
                continue;
            }

            if (!path.Contains("Resources")) {
                Log.Warning(path + " 不存在与Resources目录下！");
                continue;
            }

            bool canAddToRecord = true;
            for (int i = recordedDirs.Count - 1; i >= 0; i--) {
                if (path == recordedDirs[i] || path.StartsWith(recordedDirs[i]) && path.Replace(recordedDirs[i],  "").StartsWith("/")) {
                    Log.Warning(path + " 已经存在于 " + recordedDirs[i]);
                    canAddToRecord = false;
                    break;
                }

                if (recordedDirs[i].StartsWith(path) && recordedDirs[i].Replace(path, "").StartsWith("/")) {
                    Log.Warning("移除：" + recordedDirs[i] + ", 其存在于：" + path);
                    recordedDirs.RemoveAt(i);
                }
            }

            for (int i = recordedFils.Count - 1; i >= 0; i--) {
                if (recordedFils[i].StartsWith(path) && recordedFils[i].Replace(path, "").StartsWith("/")) {
                    Log.Warning("移除：" + recordedFils[i] + ", 其存在于：" + path);
                    recordedFils.RemoveAt(i);
                }
            }

            if (canAddToRecord) {
                Log.Debug($"add directory({path}) to recorder");
                recordedDirs.Add(path);
            }
        }
        
        AssetDatabase.SaveAssets();
        Resources.UnloadAsset(record);
        AssetDatabase.Refresh();
    }
	
    [MenuItem("Tools/Assets/Mark Files")]
    private static void MarkFiles() {
        string[] guids = Selection.assetGUIDs;
        if (guids.Length == 0) {
            return;
        }
        
        AssetBundleRecord record = AssetDatabase.LoadAssetAtPath<AssetBundleRecord>(PathHelper.Editor_RecordAssetBundlePath);
        List<string> recordedDirs = record.directories;
        List<string> recordedFils = record.files;
        foreach (var guid in guids) {
            string path = AssetDatabase.GUIDToAssetPath(guid).Replace('\\', '/');
            if (!File.Exists(path)) {
                continue;
            }

            if (!path.Contains("Resources")) {
                Log.Warning(path + " 不存在于Resources目录下！");
                continue;
            }
            
            if (path.EndsWith(".cs")) {
                continue;
            }

            bool canAddToRecord = true;
            if (recordedFils.Contains(path)) {
                Log.Warning(path + " 已经存在于 " + path);
                canAddToRecord = false;
            }

            if (canAddToRecord) {
                foreach (var dir in recordedDirs) {
                    if (path.StartsWith(dir) && path.Replace(dir, "").StartsWith("/")) {
                        Log.Warning(path + " 已经存在于 " + dir);
                        canAddToRecord = false;
                        break;
                    }
                }
            }

            if (canAddToRecord) {
                Log.Debug($"add file({path}) to recorder");
                recordedFils.Add(path);
            }
        }
        
        AssetDatabase.SaveAssets();
        Resources.UnloadAsset(record);
        AssetDatabase.Refresh();
    }
}