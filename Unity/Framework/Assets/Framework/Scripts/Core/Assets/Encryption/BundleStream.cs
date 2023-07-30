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
            for (var i = 0; i < array.Length; i++)
            {
                array[i] ^= key;
            }
            
            return index;
        }
    }
}