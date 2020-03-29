using System.IO;
using UnityEngine;

namespace Framework.Core {
    public static class PathUtility {
        public static readonly string LocalAssetBundleRootPath = $"{Application.streamingAssetsPath}/Assets/AssetBundle";
        public static readonly string HotAssetBundleRootPath = $"{Application.persistentDataPath}/Assets/AssetBundle";
        
        public static readonly string FileRootPath = $"{Application.persistentDataPath}/Files";
        public const string AssetBundleVariant = "unity3d";
        
        //public static readonly string AssetsZipPath = Application.streamingAssetsPath + "/Assets.zip";
        
        public const string AssetBundleManifestFile = "assetbundle.manifest";
        public const string AssetBundleRecorderFile = "assetbundlerecorder.byte";
        public const string AssetBundleMD5File = "assetbundlemd5s.byte";
        public static readonly string AssetBundleManifestFilePath = $"{HotAssetBundleRootPath}/{AssetBundleManifestFile}";
        public static readonly string AssetBundleRecorderFilePath = $"{HotAssetBundleRootPath}/{AssetBundleRecorderFile}";
        public static readonly string AssetBundleMD5FilePath = $"{HotAssetBundleRootPath}/{AssetBundleMD5File}";

        public static readonly string ServerPath = "http://192.168.199.131/FrameWork";
        public static readonly string AssetBundleServerPath = $"{ServerPath}/AssetBundle";
        public static readonly string AssetBundleMD5FileServerPath = $"{AssetBundleServerPath}/{AssetBundleMD5File}";

#if UNITY_EDITOR
        public const string EditorOnly = "EditorOnly";
        public const string BuildFile = "BuildFile";
        public const string BuildEachFile = "BuildEachFile";
        public const string BuildDirectory = "BuildDirectory";
        public const string BuildEachDirectory = "BuildEachDirectory";
    
        public static readonly string EditorProjectPath = System.Environment.CurrentDirectory;
        public const string EditorResourcePath = "Assets/Resources";
        public static readonly string EditorAssetBundleRootPath = $"{EditorProjectPath}/AssetBundles";
        public static readonly string EditorAssetBundlePath = $"{EditorAssetBundleRootPath}/AssetBundle";
        public static readonly string EditorAssetBundleManifestPath = $"{EditorAssetBundlePath}/{AssetBundleManifestFile}";
        public const string EditorWindowsPackagePath = "Builds/Windows/Debug.exe";
        public const string EditorAndroidPackagePath = "Builds/Android/Debug.apk";
        public const string EditoriOSPackagePath = "Builds/iOS/Debug";
        public const string EditorUploadServerPath = "../../Web/Server/FrameWork";
        public const string EditorAssetBundleServerPath = EditorUploadServerPath + "/AssetBundle";
        public const string EditorConfigRecorderPath = "Assets/Resources/ConfigBytes/ConfigRecorder.bytes";
        public const string EditorConfigExcelsPath = "Excels";
        public const string EditorConfigBytesPath = "Assets/Resources/ConfigBytes";

        public static string GetAssetBundleName(string path, bool file = true) {
            if (file) {
                while (Path.HasExtension(path)) {
                    path = path.Substring(0, path.Length - Path.GetExtension(path).Length);
                }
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