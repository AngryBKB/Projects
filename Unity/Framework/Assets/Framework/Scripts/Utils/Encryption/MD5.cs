using System.IO;
using System.Text;

namespace Framework.Cryptography
{
    public class MD5
    {
        private readonly System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create();

        public MD5()
        {
            md5.Initialize();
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
            return md5.ComputeHash(stream);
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
            return md5.ComputeHash(bytes, offset, count);
        }
    }
}