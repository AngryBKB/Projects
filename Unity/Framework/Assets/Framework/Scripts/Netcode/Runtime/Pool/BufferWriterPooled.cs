using System;
using Framework.Serialization;

namespace Framework.Netcode
{
    public readonly struct BufferWriterPooled : IDisposable
    {
        public readonly BufferWriter writer;

        public BufferWriterPooled(in BufferWriter writer)
        {
            this.writer = writer;
        }
        
        public void Dispose()
        {
            BufferPool.Release(writer);
        }
    }
}