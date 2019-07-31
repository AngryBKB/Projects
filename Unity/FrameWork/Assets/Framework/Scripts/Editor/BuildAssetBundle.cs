using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

public class BuildAssetBundle
{
    private const string AssetBundlePath = "AssetBundles";
    private const string RecordAssetBundlePath = "Assets/Framework/Scripts/Editor/ScriptObject/AssetBundleRecord.asset";

    [MenuItem("Tools/AssetBundle/打包")]
    private static void BuildBundle() {
        SetAssetBundleName(GetAllRecordFiles());

        BuildTarget target = EditorUserBuildSettings.activeBuildTarget;
        string assetBundlePath = AssetBundlePath + "/" + target;
        if (DoBuildAssetBundle(target, assetBundlePath)) {
            CopyFile(target, assetBundlePath);
            ZipAssetBundles();
            Application.OpenURL(Application.streamingAssetsPath + "/" + AssetBundlePath);   
        }
    }

    private static void SetAssetBundleName(string[] fiels) {
        RemoveAllAssetBundleNames();

        int fileCount = fiels.Length;
        BinaryBuffer buffer = new BinaryBuffer();
        for (int i = 0; i < fileCount; i++) {
            var file = fiels[i];
            string path = new Regex(@"(?<=Resources/).+(?=\.)").Match(file).Value;
            string assetBundleName = path.ToLower();
            AssetImporter.GetAtPath(file).assetBundleName = assetBundleName;
            EditorUtility.DisplayProgressBar("set AssetBundle name", file, i * 1.0f / fileCount);

            string assetName = path.Split('/').Last();

            buffer.Write(path);
            buffer.Write(assetBundleName);
            buffer.Write(assetName);
        }

        FileStream stream = new FileStream("Assets/AssetBundleConfig.bytes", FileMode.Create, FileAccess.ReadWrite, FileShare.ReadWrite);
		stream.Write(buffer.Buffer, 0, buffer.Count);
		stream.Close();
        
        AssetDatabase.Refresh();
        AssetImporter.GetAtPath("Assets/AssetBundleConfig.bytes").assetBundleName = "assetbundleconfig";
        
        EditorUtility.ClearProgressBar();
    }

    private static bool DoBuildAssetBundle(BuildTarget target, string assetBundlePath) {
        if (!Directory.Exists(assetBundlePath)) {
            Directory.CreateDirectory(assetBundlePath);
        }

        RemoveUnusedAssetBundleFile(assetBundlePath);
        var manifest = BuildPipeline.BuildAssetBundles(assetBundlePath, BuildAssetBundleOptions.ChunkBasedCompression, target);
        RemoveAllAssetBundleNames();

        return manifest != null;
    }

    private static void CopyFile(BuildTarget target, string assetBundlePath) {
        string copyToDir = Application.streamingAssetsPath + "/" + AssetBundlePath;
        if (Directory.Exists(copyToDir)) {
            Directory.Delete(copyToDir, true);
        }

        CopyDir(assetBundlePath, copyToDir);
        
        File.Move(copyToDir + "/" + target, copyToDir + "/AssetBundles");
        File.Copy(assetBundlePath + "/" + target + ".manifest", copyToDir + "/AssetBundles.manifest", true);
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
            if (fileInfo.Extension != ".manifest") {
                fileInfo.CopyTo(Path.Combine(to, fileInfo.Name));
            }
        }

        DirectoryInfo[] directoryInfos = directoryInfo.GetDirectories();
        foreach (var info in directoryInfos) {
            CopyDir(info.FullName, Path.Combine(to, info.Name));
        }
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
        AssetBundleRecord record = AssetDatabase.LoadAssetAtPath<AssetBundleRecord>(RecordAssetBundlePath);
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

    private static void ZipAssetBundles() {
        Zip.CompressDirectory(Application.streamingAssetsPath + "/" + AssetBundlePath, Application.streamingAssetsPath + "/AssetBundles.zip");
        AssetDatabase.Refresh();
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
        
        AssetDatabase.SaveAssets();
        Resources.UnloadAsset(record);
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
