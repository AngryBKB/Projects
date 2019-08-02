using System.IO;
using System.Linq;
using UnityEngine;

public class PathHelper {
    public static string AssetBundleRootPath => Application.persistentDataPath + "/AssetBundles/";
    public static string AssetBundleManifestPath => AssetBundleRootPath + "AssetBundles";
    public static string AssetBundlePathRecorderAssetName => "AssetBundlePathMap";
    public static string AssetBundlePathRecorderAssetBundleName => CRC32.Value(AssetBundlePathRecorderAssetName).ToString("x");
    public static string AssetBundlePathRecorderPath => AssetBundleRootPath + AssetBundlePathRecorderAssetBundleName;
    public static string AssetBundleZipPath => Application.streamingAssetsPath + "/AssetBundles.zip";
    public static string AssetBundleZipPassword => CRC32.Value("AssetBundles.zip").ToString("X");    //B30A35FE

#if UNITY_EDITOR
    public static string Editor_BuildAssetBundlePath => "AssetBundles";
    public static string Editor_AssetBundlePathRecorderFilePath => "Assets/" + AssetBundlePathRecorderAssetName + ".bytes";
    public static string Editor_RecordAssetBundlePath => "Assets/Framework/Scripts/Editor/ScriptObject/AssetBundleRecord.asset";

    public static string Editor_GetAssetBundleName(string path) {
        return path.ToLower();
        //return CRC32.Value(path).ToString("x");
    }
    
    public static void CopyDirectory(string from, string to) {
        if (!Directory.Exists(from)) {
            return;
        }

        Directory.CreateDirectory(to);
        string[] filenames = Directory.GetFileSystemEntries(from).Select(str => str.Replace('\\', '/')).ToArray();
        foreach (var filename in filenames) {
            if (File.Exists(filename)) {
                string fileName = Path.GetFileName(filename);
                if (!string.IsNullOrEmpty(fileName) && !filename.EndsWith(".manifest")) {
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