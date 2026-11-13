namespace Framework.Buffers
{
    public class BinaryBufferPooled : BinaryBuffer
    {
        internal bool isUsing;
        public BinaryBufferPooled(int capacity = 128) : base(capacity)
        {

        }
        
        public override void Dispose()
        {
            BinaryBufferPool.Release(this);
        }
    }
}