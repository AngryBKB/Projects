using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

public class BuildEditor {
    [MenuItem("Tools/Package/Windows", priority = 1)]
    private static void BuildWindows() {
        if (Build(BuildTarget.StandaloneWindows64, PathHelper.Editor_BuildWindowsPackagePath)) {
            Log.Debug("Build Windows Package Success!");
        }
    }
    
    [MenuItem("Tools/Package/Android", priority = 2)]
    private static void BuildAndroid() {
        if (Build(BuildTarget.Android, PathHelper.Editor_BuildAndroidPackagePath)) {
            Log.Debug("Build Android Package Success!");
        }
    }
    
    [MenuItem("Tools/Package/iOS", priority = 3)]
    private static void BuildiOS() {
        if (Build(BuildTarget.iOS, PathHelper.Editor_BuildiOSPackagePath)) {
            Log.Debug("Build iOS Package Success!");
        }
    }

    private static bool Build(BuildTarget target, string outputPath) {
        if (EditorUserBuildSettings.activeBuildTarget == target
            || EditorUserBuildSettings.SwitchActiveBuildTarget(BuildPipeline.GetBuildTargetGroup(target), target)) {
            EditorApplication.ExecuteMenuItem("Tools/Assets/Build");
            BuildPipeline.BuildPlayer(new string[] { }, outputPath, target, BuildOptions.None);
            return true;
        }

        return false;
    }
    
    [MenuItem("Tools/Assets/Build Assets")]
    private static void Build() {
        EditorApplication.ExecuteMenuItem("Tools/Assets/Build AssetBundle");
        IOHelper.DeleteFile(PathHelper.AssetsZipPath);
        Zip.CompressDirectories(new [] {PathHelper.Editor_BuildAssetBundlePath, PathHelper.Editor_AppConfigPath}, PathHelper.AssetsZipPath, 9, @"^((?!\.manifest$).)*$");
        AssetDatabase.Refresh();
        Log.Debug("Build Assets Success!");
    }
    
    [MenuItem("Tools/Assets/Build AssetBundle")]
    private static void BuildBundle() {
        EditorApplication.ExecuteMenuItem("Tools/Xlsx/Parse Xlsx");

        string assetBundlePath = PathHelper.Editor_BuildAssetBundleRootPath;
        SetAssetBundleName(GetAllRecordFiles());

        BuildTarget target = EditorUserBuildSettings.activeBuildTarget;
        string assetBundleTargetPath = Path.Combine(assetBundlePath, target.ToString());
        if (DoBuildAssetBundle(target, assetBundleTargetPath)) {
            CopyAssetBundle(assetBundleTargetPath, PathHelper.Editor_BuildAssetBundlePath, target);
            ComputeMD5(PathHelper.Editor_BuildAssetBundlePath);
            GameManager.Instance.recompressAssetBundle = true;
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
            EditorUtility.DisplayProgressBar("set AssetBundle name", file, i * 1.0f / fileCount);
            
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
        RemoveUnusedAssetBundleFile(assetBundleTargetPath);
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

    private static void RemoveUnusedAssetBundleFile(string path) {
        string[] names = AssetDatabase.GetAllAssetBundleNames();

        DirectoryInfo directoryInfo = new DirectoryInfo(path);
        FileInfo[] fileInfos = directoryInfo.GetFiles("*", SearchOption.AllDirectories);
        
        foreach (var info in fileInfos) {
            string assetBundleName = info.FullName.Replace('\\', '/').Substring(directoryInfo.FullName.Length + 1)
                .Replace(".manifest", "");
            if (!names.Contains(assetBundleName)) {
                info.Delete();
            }
        }

        DirectoryInfo[] directoryInfos = directoryInfo.GetDirectories("*", SearchOption.AllDirectories);
        foreach (var info in directoryInfos) {
            if (info.Exists && info.GetFiles("*", SearchOption.AllDirectories).Length == 0) {
                info.Delete(true);
            }
        }
    }

    private static string[] GetAllRecordFiles() {
        AssetBundleRecord record = AssetDatabase.LoadAssetAtPath<AssetBundleRecord>(PathHelper.Editor_RecordAssetBundlePath);
        HashSet<string> allFiles = new HashSet<string>();
        
        record.files.RemoveAll(str => !(str.Contains("Resources") && File.Exists(str)));
        record.directorys.RemoveAll(str => !(str.Contains("Resources") && Directory.Exists(str)));

        foreach (var file in record.files) {
            if (!file.EndsWith(".meta") && !file.EndsWith(".cs")) {
                allFiles.Add(file);
            }
        }

        foreach (var directory in record.directorys) {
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
        IOHelper.MoveFile(manifestPath, PathHelper.Editor_BuildAssetBundleManifestPath);
    }

    private static void ComputeMD5(string path) {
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
        IOHelper.DeleteDirectory(PathHelper.Editor_AssetBundleServerPath, true);
        IOHelper.CopyDirectory(PathHelper.Editor_BuildAssetBundlePath, PathHelper.Editor_AssetBundleServerPath);
        
        IOHelper.DeleteDirectory(PathHelper.Editor_AppConfigServerPath, true);
        IOHelper.CopyDirectory(PathHelper.Editor_AppConfigPath, PathHelper.Editor_AppConfigServerPath);
        
        Log.Debug("Upload AssetBundle Success!");
    }

    [MenuItem("Tools/Assets/Mark Directory")]
    private static void MarkDirectory() {
        string[] guids = Selection.assetGUIDs;
        if (guids.Length == 0) {
            return;
        }

        AssetBundleRecord record = AssetDatabase.LoadAssetAtPath<AssetBundleRecord>(PathHelper.Editor_RecordAssetBundlePath);
        List<string> recordedDir = record.directorys;
        List<string> recordedFil = record.files;
        
        foreach (var guid in guids) {
            string path = AssetDatabase.GUIDToAssetPath(guid).Replace('\\', '/');
            if (!Directory.Exists(path)) {
                continue;
            }

            if (!path.Contains("Resources")) {
                Debug.LogWarning(path + " 不存在与Resources目录下！");
                continue;
            }

            bool canAddToRecord = true;
            for (int i = recordedDir.Count - 1; i >= 0; i--) {
                if (path == recordedDir[i] || path.StartsWith(recordedDir[i]) && path.Replace(recordedDir[i],  "").StartsWith("/")) {
                    Debug.LogWarning(path + " 已经存在于 " + recordedDir[i]);
                    canAddToRecord = false;
                    break;
                }

                if (recordedDir[i].StartsWith(path) && recordedDir[i].Replace(path, "").StartsWith("/")) {
                    Debug.LogWarning("移除：" + recordedDir[i] + ", 其存在于：" + path);
                    recordedDir.RemoveAt(i);
                }
            }

            for (int i = recordedFil.Count - 1; i >= 0; i--) {
                if (recordedFil[i].StartsWith(path) && recordedFil[i].Replace(path, "").StartsWith("/")) {
                    Debug.LogWarning("移除：" + recordedFil[i] + ", 其存在于：" + path);
                    recordedFil.RemoveAt(i);
                }
            }

            if (canAddToRecord) {
                recordedDir.Add(path);
            }
        }
        
        AssetDatabase.SaveAssets();
        Resources.UnloadAsset(record);
        AssetDatabase.Refresh();
    }
	
    [MenuItem("Tools/Assets/Mark File")]
    private static void MarkFile() {
        string[] guids = Selection.assetGUIDs;
        if (guids.Length == 0) {
            return;
        }
        
        AssetBundleRecord record = AssetDatabase.LoadAssetAtPath<AssetBundleRecord>(PathHelper.Editor_RecordAssetBundlePath);
        List<string> recordedDir = record.directorys;
        List<string> recordedFil = record.files;
        foreach (var guid in guids) {
            string path = AssetDatabase.GUIDToAssetPath(guid).Replace('\\', '/');
            if (!File.Exists(path)) {
                continue;
            }

            if (!path.Contains("Resources")) {
                Debug.Log(path + " 不存在于Resources目录下！");
                continue;
            }
            
            if (path.EndsWith(".cs")) {
                continue;
            }

            bool canAddToRecord = true;
            if (recordedFil.Contains(path)) {
                Debug.LogWarning(path + " 已经存在于 " + path);
                canAddToRecord = false;
            }

            if (canAddToRecord) {
                foreach (var dir in recordedDir) {
                    if (path.StartsWith(dir) && path.Replace(dir, "").StartsWith("/")) {
                        Debug.LogWarning(path + " 已经存在于 " + dir);
                        canAddToRecord = false;
                        break;
                    }
                }
            }

            if (canAddToRecord) {
                recordedFil.Add(path);
            }
        }
        
        AssetDatabase.SaveAssets();
        Resources.UnloadAsset(record);
        AssetDatabase.Refresh();
    }
}