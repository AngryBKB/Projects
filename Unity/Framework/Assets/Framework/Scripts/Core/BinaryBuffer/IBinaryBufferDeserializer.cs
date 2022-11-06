namespace Framework.Core
{
    public interface IBinaryBufferDeserializer
    {
        void OnDeserialize(BinaryBuffer buffer);
    }
}