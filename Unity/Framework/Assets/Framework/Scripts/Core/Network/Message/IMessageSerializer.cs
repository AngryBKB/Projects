using System.IO;

namespace Framework.Core
{
    public interface IMessageSerializer
    {
        void Serialize(object message, MemoryStream stream);
        ushort Deserialize(MemoryStream stream, out object value);
    }
}