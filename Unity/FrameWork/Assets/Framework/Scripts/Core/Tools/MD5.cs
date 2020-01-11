using System;
using System.IO;
using System.Security.Cryptography;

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

        public static string Value(byte[] bytes) {
            return Value(bytes, 0, bytes.Length);
        }

        public static string Value(byte[] bytes, int offset, int count) {
            byte[] values = new MD5CryptoServiceProvider().ComputeHash(bytes, offset, count);
            return BitConverter.ToString(values).Replace("-", "");
        }
    }
}