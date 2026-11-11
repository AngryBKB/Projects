using System;
using System.Collections.Generic;

namespace Framework.Buffers
{
    public static class BinaryBufferPool
    {
        private static readonly List<BinaryBuffer> buffers = new List<BinaryBuffer>(64);
        private const int DefaultBufferCapacity = 10240;

        public static BinaryBuffer Get(int capacity = DefaultBufferCapacity)
        {
            BinaryBuffer buffer;
            var count = buffers.Count;
            if (count > 0)
            {
                var index = count - 1;
                buffer = buffers[index];
                buffers.RemoveAt(index);
            }
            else
            {
                buffer = new BinaryBufferPooled(capacity);
            }

            return buffer;
        }

        public static BinaryBuffer Get(byte[] bytes)
        {
            int capacity;
            if (bytes != null)
            {
                capacity = Math.Max(bytes.Length, DefaultBufferCapacity);
            }
            else
            {
                capacity = DefaultBufferCapacity;
            }
            
            var buffer = Get(capacity);
            buffer.CopyFrom(bytes);

            return buffer;
        }

        public static void Release(BinaryBuffer buffer)
        {
            buffer.Clear();
            buffers.Add(buffer);
        }
    }
}