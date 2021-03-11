using System.IO;
using UnityEngine;

namespace Framework.Core
{
    public static partial class PathUtility
    {
        public const bool AssetBundleNameByHash = false;
        public const string AssetBundleVariant = "unity3d";

        public const byte RecorderKey = 0xb;
        public const string AESKey = "0123456789abcdefghijklmnoqprstuv";

        public static readonly string LocalAssetBundlePath = $"{Application.streamingAssetsPath}/AssetBundle";
        public static readonly string HotAssetBundlePath = $"{Application.persistentDataPath}/AssetBundle";
        public static readonly string FileRootPath = $"{Application.persistentDataPath}/Files";

        public const string PatchesPath = "Patches";
        public const string LauncherPath = "Launcher";
        public const string assetBundleMD5Name = "md5";
        public const string assetBundleRecorderName = "recorder";

        public static string AssetBundlePatchesName => GetAssetBundleName(PatchesPath, withVariant: true);

        public static string AssetBundleLauncherName => GetAssetBundleName(LauncherPath, withVariant: true);
        public static string AssetBundleRecorderName => GetAssetBundleName(assetBundleRecorderName, withVariant: true);
        public static string AssetBundleMD5Name => GetAssetBundleName(assetBundleMD5Name, withVariant: true);
        public static readonly string AssetBundleRecorderFile = $"{HotAssetBundlePath}/{AssetBundleRecorderName}";

        public const string ServerPath = "http://192.168.199.131:7788/Framework";
        public static readonly string ServerHotAssetBundlePath = $"{ServerPath}/Hot";

        public static string GetAssetBundleName(string path, bool file = true, bool withVariant = false)
        {
            if (file && Path.HasExtension(path))
            {
                path = path.Substring(0, path.Length - Path.GetExtension(path).Length);
            }

#if UNITY_EDITOR
            if (path.StartsWith(EditorResourcePath))
            {
                path = path.Substring(EditorResourcePath.Length + 1);
            }
#endif

            var name = AssetBundleNameByHash ? MD5.Value(path) : path.ToLower();
            if (withVariant)
            {
                name = AssetBundleNameWithVariant(name);
            }

            return name;
        }

        public static string AssetBundleNameWithVariant(string name, string variant = AssetBundleVariant)
        {
            return string.IsNullOrEmpty(variant) ? name : $"{name}.{variant}";
        }
    }

#if UNITY_EDITOR
    public enum LabelType
    {
        None = 0,
        Editor = 1,
        File = 2,
        Scene = 3,
        EachScene = 4,
        Directory = 5,
        EachDirectory = 6,
    }
    
    public static partial class PathUtility
    {
        public const string MetaExt = ".meta";
        public const string ManifestExt = ".manifest";
        
        public const string SceneData = "_SceneData";
//        public static readonly string EditorOnly = LabelType.Editor.ToString();//"EditorOnly";
//        public static readonly string BuildFile = LabelType.File.ToString();//"BuildFile";
//        public static readonly string BuildScene = LabelType.Scene.ToString();//"BuildScene";
//        public static readonly string BuildEachScene = LabelType.EachScene.ToString();//"BuildEachScene";
//        public static readonly string BuildDirectory = LabelType.Directory.ToString();//"BuildDirectory";
//        public static readonly string BuildEachDirectory = LabelType.EachDirectory.ToString();//"BuildEachDirectory";
        
        public const string AssetLabelSettingFile = "Assets/Settings/AssetLabelSetting.asset";

        public static readonly string EditorProjectPath = System.Environment.CurrentDirectory;
        public const string EditorResourcePath = "Assets/Resources";
        public static readonly string EditorBuildAssetBundlePath = $"{EditorProjectPath}/AssetBundle";
        public const string EditorWindowsPackageFile = "Builds/Windows/Debug.exe";
        public const string EditorAndroidPackageFile = "Builds/Android/Debug.apk";
        public const string EditoriOSPackageFile = "Builds/iOS/Debug";
        public const string EditorUploadServerPath = "../../../Web/Server/Framework";
        public const string EditorServerAssetBundlePath = EditorUploadServerPath + "/AssetBundle";
        public const string EditorServerHotAssetBundlePath = EditorUploadServerPath + "/Hot";
        public const string EditorConfigExcelsPath = "Excels";
        public const string EditorConfigBytesPath = "Assets/Resources/ConfigBytes";
        public const string EditorConfigRecorderFile = EditorConfigBytesPath + "/ConfigRecorder.bytes";
        public const string EditorAssetsLogFile = "Assets/Logs/AssetLogs.txt";
        public const string EditorPatchesPath = EditorResourcePath + "/" + PatchesPath;

        public static BinaryBuffer ComputeMD5File(string path)
        {
            var files = IOUtility.GetFiles(path, predicate: file => file.IsNotManifestFile(), selector: file => file.AltDirStyle());
            var subLength = path.Length + 1;
            var buffer = new BinaryBuffer();
            foreach (var file in files)
            {
                var bytes = IOUtility.ReadAllBytes(file);
                buffer.Write(file.Substring(subLength));
                buffer.Write(MD5.Value(bytes));
                buffer.Write(bytes.Length);
            }

            buffer.position = 0;
            return buffer;
        }
    }
#endif
}