using System;
using System.IO;
using System.Text;
using Framework.Core;
using Framework.Logger;
using Newtonsoft.Json;

namespace Examples
{
    public class MessageSerializer : IMessageSerializer
    {
        private const int CodeSize = 2;
        private readonly byte[] cache = new byte[CodeSize];

        public void Serialize(object message, MemoryStream stream)
        {
            var type = message.GetType();
            var code = MessageTypeHelper.GetCode(type);
            var bytes = Bit(code);
            stream.Write(bytes, 0, bytes.Length);

            var str = JsonConvert.SerializeObject(message);//JsonMapper.ToJson(message);
            bytes = Encoding.UTF8.GetBytes(str);
            stream.Write(bytes, 0, bytes.Length);
        }

        public ushort Deserialize(MemoryStream stream, out object value)
        {
            var _ = stream.Read(cache, 0, CodeSize);

            var code = BitConverter.ToUInt16(cache);
            var type = MessageTypeHelper.GetType(code);

            var str = Encoding.UTF8.GetString(stream.GetBuffer(), (int)stream.Position, (int)(stream.Length - stream.Position));

            Log.Debug("{0}:{1}", type.Name, str);
            value = JsonConvert.DeserializeObject(str, type);//JsonMapper.ToObject(str, type);
            return code;
        }
        
        public byte[] Bit(ushort num)
        {
            cache[0] = (byte)(num & 0xff);
            cache[1] = (byte)((num >> 8) & 0xff);
            return cache;
        }
    }
}