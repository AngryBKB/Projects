using Framework.Serialization;

namespace Framework.Pool
{
    public static class Cache
    {
        public static readonly byte[] bytes = new byte[ushort.MaxValue];

        public static byte[] ToArray(BufferWriter writer)
        {
            if (writer.length > bytes.Length)
            {
                return writer.ToArray();
            }

            writer.CopyTo(bytes);
            return bytes;
        }
    }
}