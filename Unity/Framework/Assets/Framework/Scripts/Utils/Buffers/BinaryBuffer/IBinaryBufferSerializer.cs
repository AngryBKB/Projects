namespace Framework.Buffers
{
    public interface IBinaryBufferSerializer
    {
        void OnSerialize(BinaryBuffer buffer);
    }
}