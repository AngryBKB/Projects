using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

public class PathHelper {
    public static string AssetsRootPath => Application.persistentDataPath + "/Assets";
    public static string AssetBundleRootPath => AssetsRootPath + "/AssetBundle";
    public static string AssetBundleManifestPath => AssetBundleRootPath + "/AssetBundle";
    public static string AssetBundlePathRecorderAssetName => "AssetBundlePathRecorder";
    public static string AssetBundlePathRecorderAssetBundleName => AssetBundlePathRecorderAssetName.ToLower();//CRC32.Value(AssetBundlePathRecorderAssetName).ToString("x");
    public static string AssetBundlePathRecorderPath => Path.Combine(AssetBundleRootPath, AssetBundlePathRecorderAssetBundleName);
    public static string AppVersionPath => AssetsRootPath + "/AppConfig/Version.txt";
    public static string AssetBundleMD5FilePath => AssetsRootPath + "/AppConfig/AssetBundleMD5.txt";
    public static string FileRootPath => Application.persistentDataPath + "/Files";
    public static string AssetsZipPath => Application.streamingAssetsPath + "/Assets.zip";
    public static string AssetsZipPassword => CRC32.Value("Assets.zip").ToString("X");
    
    
    public const string ServerPath = "http://192.168.199.130/FrameWork";
    public static string AssetBundleServerPath => ServerPath + "/AssetBundle";
    public static string AssetBundleMD5FileServerPath => ServerPath + "/AppConfig/AssetBundleMD5.txt";
    public static string AppVersionServerPath => ServerPath + "/AppConfig/Version.txt";

#if UNITY_EDITOR
    public static readonly string Editor_ProjectPath = Application.dataPath.Replace("/Assets", "");
    public static string Editor_AppConfigPath => Editor_ProjectPath + "/AppConfig";
    public static string Editor_AssetBundleMD5FilePath => Editor_AppConfigPath + "/AssetBundleMD5.txt";
    public static string Editor_BuildAssetBundleRootPath => Editor_ProjectPath + "/AssetBundles";
    public static string Editor_BuildAssetBundlePath => Editor_ProjectPath + "/AssetBundles/AssetBundle";
    public static string Editor_BuildAssetBundleManifestPath => Editor_BuildAssetBundlePath + "/AssetBundle";
    public static string Editor_AssetBundlePathRecorderFilePath => "Assets/" + AssetBundlePathRecorderAssetName + ".bytes";
    public static string Editor_RecordAssetBundlePath => "Assets/Framework/Scripts/Editor/ScriptObject/AssetBundleRecord.asset";
    public static string Editor_BuildWindowsPackagePath => "Builds/Windows/Debug.exe";
    public static string Editor_BuildAndroidPackagePath => "Builds/Android/Debug.apk";
    public static string Editor_BuildiOSPackagePath => "Builds/iOS/Debug";
    public const string Editor_UploadServerPath = "../../Web/Server/FrameWork";
    public static string Editor_AssetBundleServerPath => Editor_UploadServerPath + "/AssetBundle";
    public static string Editor_AppConfigServerPath => Editor_UploadServerPath + "/AppConfig";

    public static string Editor_GetAssetBundleName(string path) {
        return path.ToLower();
        //return CRC32.Value(path).ToString("x");
    }

    public static void CopyDirectory(string from, string to, string pattern = @"[\s\S]*") {
        CopyDirectory(from.Replace('\\', '/'), to.Replace('\\', '/'), new Regex(pattern));
    }

    public static void CopyDirectory(string from, string to, Regex regex) {
        if (!Directory.Exists(from)) {
            return;
        }

        Directory.CreateDirectory(to);
        string[] files = Directory.GetFileSystemEntries(from).Select(str => str.Replace('\\', '/')).ToArray();
        foreach (var file in files) {
            if (!regex.IsMatch(file)) {
                continue;
            }
            
            if (File.Exists(file)) {
                string fileName = Path.GetFileName(file);
                if (!string.IsNullOrEmpty(fileName)) {
                    File.Copy(file, Path.Combine(to, fileName));
                }
            }
            else {
                string directoryName = file.Split('/').Last();
                if (!string.IsNullOrEmpty(directoryName)) {
                    CopyDirectory(file, Path.Combine(to, directoryName), regex);
                }
            }
        }
    }
#endif
}