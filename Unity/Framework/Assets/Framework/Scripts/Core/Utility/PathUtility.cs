using System.IO;
using UnityEngine;

namespace Framework.Core
{
    public static partial class PathUtility
    {
        public const bool AssetBundleNameByHash = false;
        public const string AssetBundleVariant = "";

        public const byte RecorderKey = 0xb;
        public const string AESKey = "0123456789abcdefghijklmnoqprstuv";

        public static readonly string LocalAssetBundlePath = $"{Application.streamingAssetsPath}/AssetBundle";
        public static readonly string HotAssetBundlePath = $"{Application.persistentDataPath}/AssetBundle";
        public static readonly string FileRootPath = $"{Application.persistentDataPath}/Files";
        public static readonly string SettingsFilePath = $"{Application.persistentDataPath}/Settings/FrameworkSettings.dat";

        public const string PatchesPath = "Patches";
        public const string LauncherPath = "Launcher";
        public const string AssetBundleMD5Name = "md5";
        public const string AssetBundleRecorderName = "recorder";

        public static readonly string AssetBundlePatchesName = GetAssetBundleName(PatchesPath, false, true);

        public static readonly string AssetBundleLauncherName = GetAssetBundleName(LauncherPath, false, true);
//        public static readonly string AssetBundleRecorderName = GetAssetBundleName(assetBundleRecorderName, withVariant: true);

        public const string ServerPath = "http://192.168.199.132:7788/Framework";
        public const string ServerHotPath = ServerPath + "/Hot";
        public const string ServerHotContentsPath = ServerHotPath + "/Contents";

        public static string GetAssetBundleName(string path, bool file = true, bool withVariant = false)
        {
            if (file && Path.HasExtension(path))
            {
                path = path.Substring(0, path.Length - Path.GetExtension(path).Length);
            }

#if UNITY_EDITOR
            if (path.StartsWith(EditorContentPath))
            {
                path = path.Substring(EditorContentPath.Length + 1);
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
    public static partial class PathUtility
    {
        public const string MetaExt = ".meta";
        public const string ManifestExt = ".manifest";
        public const string SceneData = "_SceneData";
        public const string AssetBundleSettingFile = "Assets/Settings/AssetBundleSetting.asset";

        public const string EditorContentPath = "Assets/Contents";
        public const string EditorBuildAssetBundlePath = "AssetBundle";
        public const string EditorWindowsPackageFile = "Builds/Windows/Debug.exe";
        public const string EditorAndroidPackageFile = "Builds/Android/Debug.apk";
        public const string EditoriOSPackageFile = "Builds/iOS/Debug";
        public const string EditorUploadServerPath = "../../Web/Server/Framework";
        public const string EditorServerAssetBundlePath = EditorUploadServerPath + "/AssetBundle";
        public const string EditorServerHotPath = EditorUploadServerPath + "/Hot";
        public const string EditorServerHotContentsPath = EditorServerHotPath + "/Contents";
        public const string EditorConfigExcelsPath = "Excels";
        public const string EditorConfigBytesPath = EditorContentPath + "/ConfigBytes";
        public const string EditorConfigRecorderFile = EditorConfigBytesPath + "/ConfigRecorder.bytes";
        public const string EditorAssetsLogFile = "Assets/Logs/AssetLogs.txt";
        public const string EditorPatchesPath = EditorContentPath + "/" + PatchesPath;
    }
#endif
}