using UnityEditor;
using UnityEngine;

public class PathHelper {
    public static string AssetsRootPath => Application.persistentDataPath + "/Assets";
    public static string AssetBundleRootPath => AssetsRootPath + "/AssetBundle";
    public static string AssetBundleManifestPath => AssetBundleRootPath + "/assetbundle";
    public static string AssetBundleRecorderAssetName => "AssetBundleRecorder";
    public static string AssetBundleRecorderAssetBundleName => AssetBundleRecorderAssetName.ToLower();//CRC32.Value(AssetBundlePathRecorderAssetName).ToString("x");
    public static string AssetBundleRecorderFilePath => AssetBundleRootPath + "/" + AssetBundleRecorderAssetBundleName;
    public static string AppVersionPath => AssetsRootPath + "/AppConfig/Version.txt";
    public static string AssetBundleMD5FilePath => AssetsRootPath + "/AppConfig/AssetBundleMD5.txt";
    public static string FileRootPath => Application.persistentDataPath + "/Files";
    public static string AssetsZipPath => Application.streamingAssetsPath + "/Assets.zip";
    //public static string AssetsZipPassword => CRC32.Value("Assets.zip").ToString("X");

    public const string ServerPath = "http://192.168.199.130/FrameWork";
    public static string AssetBundleServerPath => ServerPath + "/AssetBundle";
    public static string AssetBundleMD5FileServerPath => ServerPath + "/AppConfig/AssetBundleMD5.txt";
    public static string AppVersionServerPath => ServerPath + "/AppConfig/Version.txt";

#if UNITY_EDITOR
    public static readonly string Editor_ProjectPath = System.Environment.CurrentDirectory;
    public static string Editor_ResourcePath => "Assets/Resources";
    public static string Editor_AssetBundleRootPath => Editor_ProjectPath + "/AssetBundles";
    public static string Editor_AssetBundlePath => Editor_ProjectPath + "/AssetBundles/AssetBundle";
    public static string Editor_AssetBundleManifestPath => Editor_AssetBundlePath + "/assetbundle";
    public static string Editor_AssetBundleRecorderFilePath => "Assets/" + AssetBundleRecorderAssetName + ".bytes";
    public static string Editor_RecordAssetBundlePath => "Assets/Framework/Scripts/Editor/ScriptObject/AssetBundleRecord.asset";
    public static string Editor_WindowsPackagePath => "Builds/Windows/Debug.exe";
    public static string Editor_AndroidPackagePath => "Builds/Android/Debug.apk";
    public static string Editor_iOSPackagePath => "Builds/iOS/Debug";
    public const string Editor_UploadServerPath = "../../Web/Server/FrameWork";
    public static string Editor_AssetBundleServerPath => Editor_UploadServerPath + "/AssetBundle";
    public static string Editor_AppConfigPath => Editor_ProjectPath + "/AppConfig";
    public static string Editor_AssetBundleMD5FilePath => Editor_AppConfigPath + "/AssetBundleMD5.txt";
    public static string Editor_AppVersionFilePath => Editor_AppConfigPath + "/Version.txt";
    public static string Editor_AppConfigServerPath => Editor_UploadServerPath + "/AppConfig";
    public static string Editor_ConfigRecorderPath => "Assets/Resources/ConfigBytes/ConfigRecorder.bytes";
    public static string Editor_ConfigExcelsPath => "Assets/ConfigExcels";
    public static string Editor_ConfigBytesPath => "Assets/Resources/ConfigBytes";
    public static string Editor_GetAssetBundleName(string path) {
        return path.ToLower();
        //return CRC32.Value(path).ToString("x");
    }
#endif
}