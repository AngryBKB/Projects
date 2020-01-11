using System.IO;
using UnityEngine;

namespace Framework.Core {
    public static class PathHelper {
        public static readonly string AssetsRootPath = Application.persistentDataPath + "/Assets";
        public static readonly string AssetBundleRootPath = AssetsRootPath + "/AssetBundle";
        public static readonly string AssetBundleManifestAssetBundleName = AssetBundleRootPath + "/" + "assetbundle"; //CRC32.Value("assetbundle").ToString("X");
        public const string AssetBundleRecorderAssetName = "Assets/AssetBundleRecorder.bytes";
        public const string AssetBundleVariant = "unity3d";
        public static string AssetBundleRecorderAssetBundleName => "assetbundlerecorder"; //CRC32.Value(AssetBundleRecorderAssetName).ToString("X");
        public static readonly string AppVersionPath = AssetsRootPath + "/AppConfig/Version.txt";
        public static readonly string AssetBundleMD5FilePath = AssetsRootPath + "/AppConfig/AssetBundleMD5.txt";
        public static readonly string FileRootPath = Application.persistentDataPath + "/Files";
        public static readonly string AssetsZipPath = Application.streamingAssetsPath + "/Assets.zip";

        public const string ServerPath = "http://192.168.199.130/FrameWork";
        public const string AssetBundleServerPath = ServerPath + "/AssetBundle";
        public const string AssetBundleMD5FileServerPath = ServerPath + "/AppConfig/AssetBundleMD5.txt";
        public const string AppVersionServerPath = ServerPath + "/AppConfig/Version.txt";

#if UNITY_EDITOR
        public const string EditorOnly = "EditorOnly";
        public const string BuildFile = "BuildFile";
        public const string BuildEachFile = "BuildEachFile";
        public const string BuildDirectory = "BuildDirectory";
        public const string BuildEachDirectory = "BuildEachDirectory";
    
        public static readonly string EditorProjectPath = System.Environment.CurrentDirectory;
        public const string EditorResourcePath = "Assets/Resources";
        public static readonly string EditorAssetBundleRootPath = EditorProjectPath + "/AssetBundles";
        public static readonly string EditorAssetBundlePath = EditorProjectPath + "/AssetBundles/AssetBundle";
        public static readonly string EditorAssetBundleManifestPath = EditorAssetBundlePath + "/assetbundle";
        public const string EditorWindowsPackagePath = "Builds/Windows/Debug.exe";
        public const string EditorAndroidPackagePath = "Builds/Android/Debug.apk";
        public const string EditoriOSPackagePath = "Builds/iOS/Debug";
        public const string EditorUploadServerPath = "../../Web/Server/FrameWork";
        public const string EditorAssetBundleServerPath = EditorUploadServerPath + "/AssetBundle";
        public static readonly string EditorAppConfigPath = EditorProjectPath + "/AppConfig";
        public static readonly string EditorAssetBundleMD5FilePath = EditorAppConfigPath + "/AssetBundleMD5.txt";
        public static readonly string EditorAppVersionFilePath = EditorAppConfigPath + "/Version.txt";
        public const string EditorAppConfigServerPath = EditorUploadServerPath + "/AppConfig";
        public const string EditorConfigRecorderPath = "Assets/Resources/ConfigBytes/ConfigRecorder.bytes";
        public const string EditorConfigExcelsPath = "Assets/ConfigExcels";
        public const string EditorConfigBytesPath = "Assets/Resources/ConfigBytes";

        public static string EditorGetAssetBundleName(string path, bool file = true) {
            if (file) {
                while (Path.HasExtension(path)) {
                    path = path.Substring(0, path.Length - Path.GetExtension(path).Length);
                }
            }

            if (path.StartsWith(EditorResourcePath)) {
                path = path.Substring(EditorResourcePath.Length + 1);
            }

            return path.ToLower();
            //return CRC32.Value(path).ToString("X");
        }
#endif
    }
}