using System.IO;

namespace Framework.Core
{
    public class BundleStream : FileStream
    {
        private readonly byte key;
        
        public BundleStream(byte key, string path, FileMode mode, FileAccess access, FileShare share) : base(path, mode, access, share)
        {
            this.key = key;
        }
        
        public override int Read(byte[] array, int offset, int count)
        {
            var index = base.Read(array, offset, count);
            for (var i = 0; i < index; i++)
            {
                array[offset + i] ^= key;
            }
            
            return index;
        }

        public override int ReadByte()
        {
            var value = base.ReadByte();
            if (value < 0)
            {
                return value;
            }

            return value ^ key;
        }
    }
}