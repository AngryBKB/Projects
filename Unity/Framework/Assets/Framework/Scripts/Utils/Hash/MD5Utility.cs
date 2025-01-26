using System.IO;
using System.Text;
using Framework.Cryptography;

namespace Framework.Hash
{
    public static class MD5Utility
    {
        public static readonly MD5 md5 = new MD5();
        private static readonly StringBuilder sb = new StringBuilder(32);

        public static string Value(FileInfo info)
        {
            var hash = md5.Value(info);
            return HashUtility.ToString(hash);
        }

        public static string Value(Stream stream)
        {
            var hash = md5.Value(stream);
            return HashUtility.ToString(hash);
        }
        
        public static string Value(string str)
        {
            var hash = md5.Value(str);
            return HashUtility.ToString(hash);

        }
        
        public static string Value(byte[] bytes)
        {
            var hash = md5.Value(bytes);
            return HashUtility.ToString(hash);
        }
    }
}