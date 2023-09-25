using System.IO;

namespace Framework.Core
{
    public static partial class StringEx
    {

    }
    
#if UNITY_EDITOR
    public static partial class StringEx
    {
        public static string AltDirStyle(this string str)
        {
            return str.Replace(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        }
        
        public static bool IsMetaFile(this string str)
        {
            return Path.GetExtension(str) == PathUtility.MetaExt;
        }

        public static bool IsNotMetaFile(this string str)
        {
            return Path.GetExtension(str) != PathUtility.MetaExt;
        }

        public static bool IsManifestFile(this string str)
        {
            return Path.GetExtension(str) == PathUtility.ManifestExt;
        }

        public static bool IsNotManifestFile(this string str)
        {
            return Path.GetExtension(str) != PathUtility.ManifestExt;
        }
    }
#endif
}