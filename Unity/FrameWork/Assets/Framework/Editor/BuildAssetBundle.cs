using System.Collections.Generic;
using System.IO;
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
            AssetImporter.GetAtPath(file).assetBundleName =  file.Substring(0, file.LastIndexOf('.'));
        }
        
        if (!Directory.Exists(AssetBundlePath)) {
            Directory.CreateDirectory(AssetBundlePath);
        }
        
        BuildPipeline.BuildAssetBundles(AssetBundlePath, BuildAssetBundleOptions.ChunkBasedCompression, BuildTarget.StandaloneWindows);
        
        RemoveAllAssetBundleName();
        
        Application.OpenURL(AssetBundlePath);
    }

    private static void RemoveAllAssetBundleName() {
        string[] names = AssetDatabase.GetAllAssetBundleNames();
        foreach (var name in names) {
            AssetDatabase.RemoveAssetBundleName(name, true);
        }
    }

    private static string[] GetAllRecordFiles() {
        AssetBundleRecord record = AssetDatabase.LoadAssetAtPath<AssetBundleRecord>(RecordAssetBundlePath);
        List<string> allFiles = new List<string>();

        foreach (var file in record.files) {
            if (!file.ToLower().EndsWith(".meta") && !file.ToLower().EndsWith(".cs") && !allFiles.Contains(file)) {
                allFiles.Add(file);
            }
        }

        foreach (var directory in record.directorys) {
            string[] fiels = Directory.GetFiles(directory, "*", SearchOption.AllDirectories);
            foreach (var file in fiels) {
                if (!file.ToLower().EndsWith(".meta") && !file.ToLower().EndsWith(".cs") && !allFiles.Contains(file)) {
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
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!Directory.Exists(path)) {
                continue;
            }

            bool canAddToRecord = true;
            for (int i = recordedDir.Count - 1; i >= 0; i--) {
                if (path == recordedDir[i] || path.StartsWith(recordedDir[i])) {
                    Debug.LogWarning(path + " 已经存在于 " + recordedDir[i]);
                    canAddToRecord = false;
                    break;
                }
                
                if (recordedDir[i].StartsWith(path)) {
                    Debug.LogWarning("移除：" + recordedDir[i] + ", 其存在于：" + path);
                    recordedDir.RemoveAt(i);
                }
            }

            for (int i = recordedFil.Count - 1; i >= 0; i--) {
                if (recordedFil[i].StartsWith(path)) {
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
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!File.Exists(path) || path.ToLower().EndsWith(".cs")) {
                continue;
            }

            bool canAddToRecord = true;
            foreach (var dir in recordedDir) {
                if (path.StartsWith(dir) || dir == path) {
                    Debug.LogWarning(path +" 已经存在于 " + dir);
                    canAddToRecord = false;
                    break;
                }
            }

            if (canAddToRecord) {
                recordedFil.Add(path);
            }
        }

        AssetDatabase.Refresh();
    }
}
