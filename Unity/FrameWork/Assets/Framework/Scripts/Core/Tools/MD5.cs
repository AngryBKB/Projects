using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Framework.Core {
    public class MD5 {
        public static string ValueFromFile(string fileName) {
            var stream = File.Open(fileName, FileMode.Open);
            string value = Value(stream);
            stream.Close();
            return value;
        }

        public static string Value(Stream stream) {
            byte[] values = new MD5CryptoServiceProvider().ComputeHash(stream);
            return BitConverter.ToString(values).Replace("-", "");
        }

        public static string Value(string str)
        {
            var bytes = Encoding.UTF8.GetBytes(str);
            return Value(bytes);
        }

        public static string Value(byte[] bytes) {
            return Value(bytes, 0, bytes.Length);
        }

        public static string Value(byte[] bytes, int offset, int count) {
            byte[] values = new MD5CryptoServiceProvider().ComputeHash(bytes, offset, count);
            return ToHash(values);
        }
        
        private static string ToHash(byte[] data)
        {
            var sb = new StringBuilder();
            foreach (var t in data)
                sb.Append(t.ToString("x2"));
            return sb.ToString();
        }
    }
}