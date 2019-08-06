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
    public static string AppConfigVersionPath => AssetsRootPath + "/AppConfig/Version.txt";
    public static string FileRootPath => Application.persistentDataPath + "/Files";
    public static string AssetsZipPath => Application.streamingAssetsPath + "/Assets.zip";
    public static string AssetsZipPassword => CRC32.Value("Assets.zip").ToString("X");

#if UNITY_EDITOR
    public static readonly string Editor_ProjectPath = Application.dataPath.Replace("/Assets", "");
    public static string Editor_AppConfigPath => Editor_ProjectPath + "/AppConfig";
    public static string Editor_BuildAssetBundleRootPath => Editor_ProjectPath + "/AssetBundles";
    public static string Editor_BuildAssetBundlesPath => Editor_ProjectPath + "/AssetBundles/AssetBundle";
    public static string Editor_BuildAssetBundleManifestPath => Editor_BuildAssetBundlesPath + "/AssetBundle";
    public static string Editor_AssetBundlePathRecorderFilePath => "Assets/" + AssetBundlePathRecorderAssetName + ".bytes";
    public static string Editor_RecordAssetBundlePath => "Assets/Framework/Scripts/Editor/ScriptObject/AssetBundleRecord.asset";
    public static string Editor_BuildWindowsPackagePath => "Builds/Windows/Debug.exe";
    public static string Editor_BuildAndroidPackagePath => "Builds/Android/Debug.apk";
    public static string Editor_BuildiOSPackagePath => "Builds/iOS/Debug";

    public static string Editor_GetAssetBundleName(string path) {
        return path.ToLower();
        //return CRC32.Value(path).ToString("x");
    }

    public static void CopyDirectory(string from, string to, string patern = @"[\s\S]*") {
        CopyDirectory(from.Replace('\\', '/'), to.Replace('\\', '/'), new Regex(patern));
    }

    public static void CopyDirectory(string from, string to, Regex regex) {
        if (!Directory.Exists(from)) {
            return;
        }

        Directory.CreateDirectory(to);
        string[] filenames = Directory.GetFileSystemEntries(from).Select(str => str.Replace('\\', '/')).ToArray();
        foreach (var filename in filenames) {
            if (!regex.IsMatch(filename)) {
                continue;
            }
            
            if (File.Exists(filename)) {
                string fileName = Path.GetFileName(filename);
                if (!string.IsNullOrEmpty(fileName)) {
                    File.Copy(filename, Path.Combine(to, fileName));
                }
            }
            else {
                string directoryname = filename.Split('/').Last();
                if (!string.IsNullOrEmpty(directoryname)) {
                    CopyDirectory(filename, Path.Combine(to, directoryname));
                }
            }
        }
    }
#endif
}