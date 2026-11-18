using System;
using Framework.Serialization;

namespace Framework.Pool
{
    public static class ByteCache
    {
        private static readonly byte[] bytes = new byte[ushort.MaxValue];

        public static int ToArray(BufferWriter writer, out byte[] array)
        {
            var count = writer.length;
            if (count > bytes.Length)
            {
                array = writer.ToArray();
            }
            else
            {
                writer.CopyTo(bytes);
                array = bytes;
            }

            return count;
        }

        public static ArraySegment<byte> ToArray(BufferWriter writer)
        {
            var count = ToArray(writer, out var array);
            return new ArraySegment<byte>(array, 0, count);
        }
    }
}