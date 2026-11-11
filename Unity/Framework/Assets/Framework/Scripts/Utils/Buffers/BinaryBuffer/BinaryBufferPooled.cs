using System;

namespace Framework.Buffers
{
    public class BinaryBufferPooled : BinaryBuffer, IDisposable
    {
        public BinaryBufferPooled(int capacity = 128) : base(capacity)
        {

        }
        
        public override void Dispose()
        {
            BinaryBufferPool.Release(this);
        }
    }
}