using System.IO;
using System.Text;

namespace Framework.Cryptography
{
    public static class HashUtility
    {
        public static readonly MD5 md5 = new MD5();
        public static readonly CRC32 crc32 = new CRC32();

        #region MD5

        public static string MD5Value(FileInfo info)
        {
            var hash = md5.Value(info);
            return ToString(hash);
        }

        public static string MD5Value(Stream stream)
        {
            var hash = md5.Value(stream);
            return ToString(hash);
        }
        
        public static string MD5Value(string str)
        {
            var hash = md5.Value(str);
            return ToString(hash);
        }
        
        public static string MD5Value(byte[] bytes)
        {
            var hash = md5.Value(bytes);
            return ToString(hash);
        }

        #endregion

        #region CRC32

        public static string CRC32Value(FileInfo info)
        {
            var hash = crc32.Value(info);
            return ToString(hash);
        }

        public static string CRC32Value(Stream stream)
        {
            var hash = crc32.Value(stream);
            return ToString(hash);
        }
        
        public static string CRC32Value(string str)
        {
            var hash = crc32.Value(str);
            return ToString(hash);
        }
        
        public static string CRC32Value(byte[] bytes)
        {
            var hash = crc32.Value(bytes);
            return ToString(hash);
        }
        
        public static string CRC32Value(byte[] bytes, int offset, int count)
        {
            var hash = crc32.Value(bytes, offset, count);
            return ToString(hash);
        }

        #endregion
        
        public static string ToString(byte[] data)
        {
            if (data == null)
            {
                return string.Empty;
            }
            
            var sb = new StringBuilder();
            foreach (var t in data)
            {
                sb.Append($"{t:x2}");
            }

            return sb.ToString();
        }
    }
}