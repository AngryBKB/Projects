using System.IO;

namespace Framework.Core
{
    public interface IMessageSerializer
    {
        void Serialize(object message, MemoryStream stream);
        object Deserialize(MemoryStream stream);
    }
}