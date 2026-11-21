using System.IO;
using System.Text;

namespace Framework.Cryptography
{
    public class CRC32
    {
        private readonly CRC32Algorithm crc32 = new CRC32Algorithm();

        public CRC32()
        {
            crc32.Initialize();
        }
        
        public byte[] Value(FileInfo info)
        {
            if (!info.Exists)
            {
                return null;
            }
            
            using var stream = info.Open(FileMode.Open, FileAccess.Read, FileShare.Read);
            var value = Value(stream);
            stream.Close();
            return value;
        }

        public byte[] Value(Stream stream)
        {
            return crc32.ComputeHash(stream);
        }

        public byte[] Value(string str)
        {
            var bytes = Encoding.UTF8.GetBytes(str);
            return Value(bytes, 0, bytes.Length);
        }

        public byte[] Value(byte[] bytes)
        {
            return Value(bytes, 0, bytes.Length);
        }

        public byte[] Value(byte[] bytes, int offset, int count)
        {
            return crc32.ComputeHash(bytes, offset, count);
        }
    }    
}
