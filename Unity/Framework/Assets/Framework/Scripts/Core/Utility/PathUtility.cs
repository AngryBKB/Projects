using UnityEngine;

namespace Framework.Core
{
    public static partial class PathUtility
    {
        public static readonly string HotAssetBundlePath = $"{Application.persistentDataPath}/PlatformService.buildPlatform";

        public const string AssetBundleMD5Name = "md5";

        public const string ServerPath = "http://192.168.24.65:7788/Framework";
        public const string ServerHotPath = ServerPath + "/Hot";
        public const string ServerHotContentsPath = ServerHotPath + "/Contents";
    }

#if UNITY_EDITOR
    public static partial class PathUtility
    {
        public const string MetaExt = ".meta";
        public const string ManifestExt = ".manifest";

        public const string EditorUploadServerPath = "../../Web/Server/Framework";
        public const string EditorServerHotPath = EditorUploadServerPath + "/Hot";
        public const string EditorServerHotContentsPath = EditorServerHotPath + "/Contents";
    }
#endif
}