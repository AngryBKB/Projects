using System.IO;
using System.Text;

namespace Framework.Core
{
    public class CRC32
    {
        private static readonly CRC32Algorithm crc32 = new CRC32Algorithm();
        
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
            var values = crc32.ComputeHash(stream);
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
            var values = crc32.ComputeHash(bytes, offset, count);
            return HashUtility.ToString(values);
        }

        public static byte[] ValueRaw(byte[] bytes, int offset, int count)
        {
            return crc32.ComputeHash(bytes, offset, count);
        }
    }    
}
