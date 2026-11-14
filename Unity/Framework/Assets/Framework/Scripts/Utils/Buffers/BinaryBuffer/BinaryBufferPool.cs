using System;
using System.Collections.Generic;

namespace Framework.Buffers
{
    public static class BinaryBufferPool
    {
        private static readonly Queue<BinaryBufferPooled> buffers = new Queue<BinaryBufferPooled>(64);
        private const int DefaultBufferCapacity = 10240;

        public static BinaryBufferPooled Get(int capacity = DefaultBufferCapacity)
        {
            BinaryBufferPooled buffer;
            var count = buffers.Count;
            if (count > 0)
            {
                buffer = buffers.Dequeue();
            }
            else
            {
                buffer = new BinaryBufferPooled(capacity);
            }

            buffer.isUsing = true;
            return buffer;
        }

        public static BinaryBufferPooled Get(byte[] bytes)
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

        public static void Release(BinaryBufferPooled buffer)
        {
            if (!buffer.isUsing)
            {
                return;
            }
            
            buffer.isUsing = false;
            buffer.Clear();

            if (buffers.Count < 100)
            {
                buffers.Enqueue(buffer);
            }
        }
    }
}