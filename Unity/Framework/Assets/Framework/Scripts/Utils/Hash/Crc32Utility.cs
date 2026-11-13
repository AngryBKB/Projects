using System;
using System.IO;
using System.Text;
using Framework.Cryptography;

namespace Framework.Hash
{
    public static class Crc32Utility
    {
        private static readonly CRC32 crc32 = new CRC32();
        private static readonly StringBuilder sb = new StringBuilder(8);

        public static string Value(FileInfo info)
        {
            var hash = crc32.Value(info);
            return HashUtility.ToString(hash);
        }

        public static string Value(Stream stream)
        {
            var hash = crc32.Value(stream);
            return HashUtility.ToString(hash);
        }
        
        public static string Value(string str)
        {
            var hash = crc32.Value(str);
            return HashUtility.ToString(hash);
        }
        
        public static string Value(byte[] bytes)
        {
            var hash = crc32.Value(bytes);
            return HashUtility.ToString(hash);
        }
        
        public static string Value(byte[] bytes, int offset, int count)
        {
            var hash = crc32.Value(bytes, offset, count);
            return HashUtility.ToString(hash);
        }
        
        public static string Value(ArraySegment<byte> segment)
        {
            var hash = crc32.Value(segment.Array, segment.Offset, segment.Count);
            return HashUtility.ToString(hash);
        }
        
        public static byte[] RawValue(byte[] bytes, int offset, int count)
        {
            var hash = crc32.Value(bytes, offset, count);
            return hash;
        }
        
        public static byte[] RawValue(ArraySegment<byte> segment)
        {
            var hash = crc32.Value(segment.Array, segment.Offset, segment.Count);
            return hash;
        }
    }
}