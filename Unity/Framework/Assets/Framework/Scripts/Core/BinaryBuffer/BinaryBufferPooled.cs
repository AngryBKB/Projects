using System;

namespace Framework.Core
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