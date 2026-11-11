namespace Framework.Buffers
{
    public interface IBinaryBufferDeserializer
    {
        void OnDeserialize(BinaryBuffer buffer);
    }
}