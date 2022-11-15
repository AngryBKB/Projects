using System.IO;
using System.Text;

namespace Framework.Core
{
    public class MD5
    {
        private static readonly System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create();

        public static string ValueFromFile(string fileName)
        {
            var stream = File.Open(fileName, FileMode.Open);
            var value = Value(stream);
            stream.Close();
            return value;
        }

        public static string Value(Stream stream)
        {
            var values = md5.ComputeHash(stream);
            return ToHash(values);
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
            return ToHash(values);
        }

        public static byte[] ValueRaw(byte[] bytes, int offset, int count)
        {
            return md5.ComputeHash(bytes, offset, count);
        }

        public static string ToHash(byte[] data)
        {
            var sb = new StringBuilder();
            foreach (var t in data)
            {
                sb.Append($"{t:x2}");
            }

            return sb.ToString();
        }
    }
}