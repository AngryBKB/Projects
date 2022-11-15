
namespace Framework.Core
{
    public static partial class PathUtility
    {
        public const string ServerPath = "http://192.168.24.65:7788/Framework";
    }

#if UNITY_EDITOR
    public static partial class PathUtility
    {
        public const string MetaExt = ".meta";
        public const string ManifestExt = ".manifest";
    }
#endif
}