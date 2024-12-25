using System;

namespace Framework.Core
{
    public readonly struct BinaryBufferHolder : IDisposable
    {
        public readonly BinaryBuffer buffer;

        public BinaryBufferHolder(BinaryBuffer buffer)
        {
            this.buffer = buffer;
        }

        public void Dispose()
        {
            BinaryBufferPool.Release(buffer);
        }
    }
}