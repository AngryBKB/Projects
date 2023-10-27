using System.Runtime.CompilerServices;

namespace Framework.Core
{
    public static partial class PathUtility
    {
        public const string ServerPath = "http://192.168.24.65:7788/Framework";

        [MethodImpl((MethodImplOptions)256)]
        public static string Combine(string path1, string path2)
        {
            return StringUtility.Format("{0}/{1}", path1, path2);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static string GetFileLoadPath(string path)
        {
            return StringUtility.Format("file://{0}", path);
        }
    }

#if UNITY_EDITOR
    public static partial class PathUtility
    {
        public const string MetaExt = ".meta";
        public const string ManifestExt = ".manifest";
    }
#endif
}