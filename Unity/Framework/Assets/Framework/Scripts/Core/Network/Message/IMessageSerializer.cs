using System.IO;

namespace Framework.Core
{
    public interface IMessageSerializer
    {
        void Serialize(object message, Stream stream);
        ushort Deserialize(Stream stream, out object value);
    }
}