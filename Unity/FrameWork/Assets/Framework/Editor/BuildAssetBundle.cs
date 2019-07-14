using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

public class BuildAssetBundle
{
    private const string AssetBundlePath = "AssetBundles";
    private const string RecordAssetBundlePath = "Assets/Framework/AssetBundleRecord.asset";

    [MenuItem("Tools/AssetBundle/打包")]
    private static void BuildBundle() {
        string[] allFiles = GetAllRecordFiles();

        RemoveAllAssetBundleName();
        
        foreach (var file in allFiles) {
            AssetImporter.GetAtPath(file).assetBundleName = new Regex(@"(?<=Resources/).+(?=\.)").Match(file).Value;
        }

        BuildTarget target = EditorUserBuildSettings.activeBuildTarget;
        string assetBundlePath = AssetBundlePath + "/" + target;
        
        if (!Directory.Exists(assetBundlePath)) {
            Directory.CreateDirectory(assetBundlePath);
        }
        
        BuildPipeline.BuildAssetBundles(assetBundlePath, BuildAssetBundleOptions.ChunkBasedCompression, target);
        
        RemoveAllAssetBundleName();

        RenameManifest(assetBundlePath, target.ToString(), AssetBundlePath);

        string copyToDir = Application.streamingAssetsPath + "/" + AssetBundlePath;
        if (Directory.Exists(copyToDir)) {
            Directory.Delete(copyToDir, true);
        }

        CopyDir(assetBundlePath, copyToDir);
        
        Application.OpenURL(Application.streamingAssetsPath + "/" + AssetBundlePath);
    }

    private static void CopyDir(string from, string to) {
        if (!Directory.Exists(from)) {
            return;
        }

        if (!Directory.Exists(to)) {
            Directory.CreateDirectory(to);
        }
        
        DirectoryInfo directoryInfo = new DirectoryInfo(from);
        FileInfo[] fileInfos = directoryInfo.GetFiles();
        foreach (var fileInfo in fileInfos) {
            fileInfo.CopyTo(Path.Combine(to, fileInfo.Name));
        }

        DirectoryInfo[] directoryInfos = directoryInfo.GetDirectories();
        foreach (var info in directoryInfos) {
            CopyDir(info.FullName, Path.Combine(to, info.Name));
        }
    }

    private static void RenameManifest(string path, string oldName, string newName) {
        FileInfo fileInfo = new FileInfo(Path.Combine(path, oldName));
        if (fileInfo.Exists)
            fileInfo.MoveTo(Path.Combine(path, newName));
        
        fileInfo = new FileInfo(Path.Combine(path, oldName + ".manifest"));
        if (fileInfo.Exists)
            fileInfo.MoveTo(Path.Combine(path, newName + ".manifest"));
    }

    private static void RemoveAllAssetBundleName() {
        string[] names = AssetDatabase.GetAllAssetBundleNames();
        foreach (var name in names) {
            AssetDatabase.RemoveAssetBundleName(name, true);
        }
    }

    private static string[] GetAllRecordFiles() {
        AssetBundleRecord record = AssetDatabase.LoadAssetAtPath<AssetBundleRecord>(RecordAssetBundlePath);
        HashSet<string> allFiles = new HashSet<string>();
        
        record.files.RemoveAll(str => !(str.Contains("Resources") && File.Exists(str)));
        record.directorys.RemoveAll(str => !(str.Contains("Resources") && Directory.Exists(str)));

        foreach (var file in record.files) {
            if (!file.ToLower().EndsWith(".meta") && !file.ToLower().EndsWith(".cs")) {
                allFiles.Add(file);
            }
        }

        foreach (var directory in record.directorys) {
            string[] files = Directory.GetFiles(directory, "*", SearchOption.AllDirectories);
            foreach (var file in files) {
                if (!file.ToLower().EndsWith(".meta") && !file.ToLower().EndsWith(".cs")) {
                    allFiles.Add(file.Replace('\\', '/'));
                }
            }
        }

        return allFiles.ToArray();
    }

    [MenuItem("Tools/AssetBundle/标记文件夹")]
    private static void MarkDirectory() {
        string[] guids = Selection.assetGUIDs;
        if (guids.Length == 0) {
            return;
        }

        AssetBundleRecord record = AssetDatabase.LoadAssetAtPath<AssetBundleRecord>(RecordAssetBundlePath);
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
        
        AssetDatabase.Refresh();
    }
	
    [MenuItem("Tools/AssetBundle/标记文件")]
    private static void MarkFile() {
        string[] guids = Selection.assetGUIDs;
        if (guids.Length == 0) {
            return;
        }
        
        AssetBundleRecord record = AssetDatabase.LoadAssetAtPath<AssetBundleRecord>(RecordAssetBundlePath);
        List<string> recordedDir = record.directorys;
        List<string> recordedFil = record.files;
        foreach (var guid in guids) {
            string path = AssetDatabase.GUIDToAssetPath(guid).Replace('\\', '/');
            if (!File.Exists(path)) {
                continue;
            }

            if (!path.Contains("Resources")) {
                Debug.Log(path + " 不存在与Resources目录下！");
                continue;
            }
            
            if (path.ToLower().EndsWith(".cs")) {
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

        AssetDatabase.Refresh();
    }
}
