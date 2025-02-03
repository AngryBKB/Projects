using System;
using Framework.Serialization;

namespace Framework.Netcode
{
    public readonly struct BufferReaderPooled : IDisposable
    {
        public readonly BufferReader reader;

        public BufferReaderPooled(in BufferReader reader)
        {
            this.reader = reader;
        }
        
        public void Dispose()
        {
            BufferPool.Release(reader);
        }
    }
}