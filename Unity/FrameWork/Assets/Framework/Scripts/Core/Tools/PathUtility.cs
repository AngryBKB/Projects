using System.IO;
using UnityEngine;

namespace Framework.Core {
    public static class PathUtility {
        public static readonly string LocalAssetBundlePath = $"{Application.streamingAssetsPath}/AssetBundle";
        public static readonly string HotAssetBundlePath = $"{Application.persistentDataPath}/AssetBundle";
        public static readonly string FileRootPath = $"{Application.persistentDataPath}/Files";
        
        public const string AssetBundleVariant = "";
        
        //public static readonly string AssetsZipPath = Application.streamingAssetsPath + "/Assets.zip";
        
        //public const string AssetBundleManifestFile = "AssetBundle";
        public const string AssetBundleRecorderFile = "assetbundlerecorder";
        public const string AssetBundleMD5File = "assetbundlemd5";
        //public static readonly string AssetBundleManifestFilePath = $"{HotAssetBundlePath}/{AssetBundleManifestFile}";
        public static readonly string AssetBundleRecorderFilePath = $"{HotAssetBundlePath}/{AssetBundleRecorderFile}";
        public static readonly string AssetBundleMD5FilePath = $"{HotAssetBundlePath}/{AssetBundleMD5File}";

        public const string ServerPath = "http://192.168.199.131/FrameWork";
        public static readonly string ServerHotAssetBundlePath = $"{ServerPath}/Hot";

#if UNITY_EDITOR
        public const string EditorOnly = "EditorOnly";
        public const string BuildFile = "BuildFile";
        public const string BuildEachFile = "BuildEachFile";
        public const string BuildDirectory = "BuildDirectory";
        public const string BuildEachDirectory = "BuildEachDirectory";
    
        public static readonly string EditorProjectPath = System.Environment.CurrentDirectory;
        public const string EditorResourcePath = "Assets/Resources";
        public static readonly string EditorBuildAssetBundlePath = $"{EditorProjectPath}/AssetBundle";
        public const string EditorWindowsPackagePath = "Builds/Windows/Debug.exe";
        public const string EditorAndroidPackagePath = "Builds/Android/Debug.apk";
        public const string EditoriOSPackagePath = "Builds/iOS/Debug";
        public const string EditorUploadServerPath = "../../Web/Server/FrameWork";
        public const string EditorServerAssetBundlePath = EditorUploadServerPath + "/AssetBundle";
        public const string EditorServerHotAssetBundlePath = EditorUploadServerPath + "/Hot";
        public const string EditorConfigRecorderPath = "Assets/Resources/ConfigBytes/ConfigRecorder.bytes";
        public const string EditorConfigExcelsPath = "Excels";
        public const string EditorConfigBytesPath = "Assets/Resources/ConfigBytes";

        public static string GetAssetBundleName(string path, bool file = true) {
            if (file && Path.HasExtension(path)) {
                path = path.Substring(0, path.Length - Path.GetExtension(path).Length);
            }

            if (path.StartsWith(EditorResourcePath)) {
                path = path.Substring(EditorResourcePath.Length + 1);
            }

            return path.ToLower();
            //return CRC32.Value(path).ToString("x");
        }
#endif
    }
}