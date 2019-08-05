using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

public class PathHelper {
    #region AssetBundle

    public static string AssetBundleRootPath => Application.persistentDataPath + "/AssetBundles/";
    public static string AssetBundleManifestPath => AssetBundleRootPath + "AssetBundles";
    public static string AssetBundlePathRecorderAssetName => "AssetBundlePathRecorder";
    public static string AssetBundlePathRecorderAssetBundleName => CRC32.Value(AssetBundlePathRecorderAssetName).ToString("x");
    public static string AssetBundlePathRecorderPath => AssetBundleRootPath + AssetBundlePathRecorderAssetBundleName;
    public static string AssetBundleZipPath => Application.streamingAssetsPath + "/AssetBundles.zip";
    public static string AssetBundleZipPassword => CRC32.Value("AssetBundles.zip").ToString("X");    //B30A35FE

    #endregion


    #region File

    public static string AppConfigVersionPath => AssetBundleRootPath + "AppConfig/Version.txt";
    public static string FileRootPath => Application.persistentDataPath + "/" + CRC32.Value("Files") + "/";

    #endregion
    

#if UNITY_EDITOR
    public static string Editor_BuildAssetBundlePath => "AssetBundles";
    public static string Editor_AssetBundlePathRecorderFilePath => "Assets/" + AssetBundlePathRecorderAssetName + ".bytes";
    public static string Editor_RecordAssetBundlePath => "Assets/Framework/Scripts/Editor/ScriptObject/AssetBundleRecord.asset";
    public static string Editor_BuildAndroidPackagePath => "Builds/Android/Debug.apk";

    public static string Editor_GetAssetBundleName(string path) {
        return path.ToLower();
        //return CRC32.Value(path).ToString("x");
    }
    
    public static void CopyDirectory(string from, string to, string patern = @"[\s\S]*") {
        CopyDirectory(from, to, new Regex(patern));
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