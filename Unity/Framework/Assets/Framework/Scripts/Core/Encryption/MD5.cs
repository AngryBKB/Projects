using System.IO;
using System.Text;

namespace Framework.Core
{
    public class MD5
    {
        private static readonly System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create();
        
        public static string Value(FileInfo info)
        {
            if (!info.Exists)
            {
                return string.Empty;
            }
            
            var stream = info.Open(FileMode.Open, FileAccess.Read, FileShare.Read);
            var value = Value(stream);
            stream.Close();
            return value;
        }

        public static string Value(Stream stream)
        {
            var values = md5.ComputeHash(stream);
            return HashUtility.ToString(values);
        }

        public static string Value(string str)
        {
            var bytes = Encoding.UTF8.GetBytes(str);
            return Value(bytes);
        }

        public static string Value(byte[] bytes)
        {
            return Value(bytes, 0, bytes.Length);
        }

        public static string Value(byte[] bytes, int offset, int count)
        {
            var values = md5.ComputeHash(bytes, offset, count);
            return HashUtility.ToString(values);
        }

        public static byte[] ValueRaw(byte[] bytes, int offset, int count)
        {
            return md5.ComputeHash(bytes, offset, count);
        }
    }
}