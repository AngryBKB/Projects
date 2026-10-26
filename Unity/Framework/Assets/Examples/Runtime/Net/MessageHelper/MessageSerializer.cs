using System;
using System.IO;
using System.Text;
using Framework.Logger;
using Newtonsoft.Json;
using Framework.Network;

namespace Examples
{
    public class MessageSerializer : IMessageSerializer
    {
        private const int CodeSize = 2;
        private readonly byte[] cache = new byte[CodeSize];

        public void Serialize(object message, Stream stream)
        {
            var type = message.GetType();
            var code = MessageTypeHelper.GetCode(type);
            var bytes = Bit(code);
            stream.Write(bytes, 0, bytes.Length);

            var str = JsonConvert.SerializeObject(message);
            if (Log.IsLogTypeAllowed(LogType.Log))
            {
                Log.DebugFormat("{0}:{1}", type.Name, str);
            }

            bytes = Encoding.UTF8.GetBytes(str);
            stream.Write(bytes, 0, bytes.Length);
        }

        public ushort Deserialize(Stream stream, out object value)
        {
            _ = stream.Read(cache, 0, CodeSize);

            var code = BitConverter.ToUInt16(cache);
            var type = MessageTypeHelper.GetType(code);

            var length = (int) (stream.Length - stream.Position);
            var bytes = new byte[length];
            _ = stream.Read(bytes, 0, length);

            var str = Encoding.UTF8.GetString(bytes);

            if (Log.IsLogTypeAllowed(LogType.Log))
            {
                Log.DebugFormat("{0}:{1}", type.Name, str);
            }
            
            value = JsonConvert.DeserializeObject(str, type);
            return code;
        }

        private byte[] Bit(ushort num)
        {
            cache[0] = (byte) (num & 0xff);
            cache[1] = (byte) ((num >> 8) & 0xff);
            return cache;
        }
    }
}