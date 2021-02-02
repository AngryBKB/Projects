using System.IO;
using UnityEngine;

namespace Framework.Core {
    public static class PathUtility
    {
        public static readonly bool assetBundleNameByHash = true;
//        public static bool AssetBundleNameByHash
//        {
//            get
//            {
//                UnityEditor EditorPrefs
//            }
//            set { assetBundleNameByHash = value; }
//        }

        public const string MetaExt = ".meta";
        public const string ManifestExt = ".manifest";
        public const string AssetBundleVariant = "";

        public static readonly string LocalAssetBundlePath = $"{Application.streamingAssetsPath}/AssetBundle";
        public static readonly string HotAssetBundlePath = $"{Application.persistentDataPath}/AssetBundle";
        public static readonly string FileRootPath = $"{Application.persistentDataPath}/Files";
        
        //public static readonly string AssetsZipPath = Application.streamingAssetsPath + "/Assets.zip";

        public const string LauncherPath = "Launcher";
        public const string assetBundleRecorderFile = "recorder";//"assetbundlerecorder";
        public const string assetBundleMD5File = "assetbundlemd5";
        //public const string AssetBundleManifestFile = "AssetBundle";

        public static string AssetBundleLauncherFile
        {
            get { return GetAssetBundleName(LauncherPath, withVariant: true); }
        }
        
        public static string AssetBundleRecorderFile => GetAssetBundleName(assetBundleRecorderFile, withVariant:true);

        public static string AssetBundleMD5File => GetAssetBundleName(assetBundleMD5File, withVariant:true);

        //public static readonly string AssetBundleManifestFilePath = $"{HotAssetBundlePath}/{AssetBundleManifestFile}";
        public static readonly string AssetBundleRecorderFilePath = $"{HotAssetBundlePath}/{AssetBundleRecorderFile}";
        //public static readonly string AssetBundleMD5FilePath = $"{HotAssetBundlePath}/{AssetBundleMD5File}";

        public const string ServerPath = "http://192.168.209.1/FrameWork";
        public static readonly string ServerHotAssetBundlePath = $"{ServerPath}/Hot";

#if UNITY_EDITOR
        public const string SceneEx = "_sd";
        public const string EditorOnly = "EditorOnly";
        public const string BuildFile = "BuildFile";
        public const string BuildScene = "BuildScene";
        public const string BuildEachScene = "BuildEachScene";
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
        public const string EditorAssetBuildLogPath = "Assets/Logs/log.txt";
#endif
        
        public static string GetAssetBundleName(string path, bool file = true, bool withVariant = false) {
            if (file && Path.HasExtension(path)) {
                path = path.Substring(0, path.Length - Path.GetExtension(path).Length);
            }

#if UNITY_EDITOR
            if (path.StartsWith(EditorResourcePath)) {
                path = path.Substring(EditorResourcePath.Length + 1);
            }
#endif

            var name = assetBundleNameByHash ? MD5.Value(path) : path.ToLower();

            if (withVariant) {
                name = AssetBundleNameCombineVariant(name);
            }

            return name;
        }

        public static string AssetBundleNameCombineVariant(string name, string variant = AssetBundleVariant) {
            return string.IsNullOrEmpty(variant) ? name : $"{name}.{variant}";
        }
        
        public static BinaryBuffer ComputeMD5File(string path) {
            var files = IOUtility.GetFiles(path, predicate: file => file.IsNotManifestFile(), selector: file => file.AltDirStyle());
            var subLength = path.Length + 1;
            var buffer = new BinaryBuffer();
            foreach (var file in files) {
                var bytes = IOUtility.ReadAllBytes(file);
                buffer.Write(file.Substring(subLength));
                buffer.Write(MD5.Value(bytes));
                buffer.Write(bytes.Length);
            }

            buffer.position = 0;
            return buffer;
        }
    }
}