using System.Collections.Generic;

namespace Framework.Core
{
    public class NetMessage
    {
        public readonly string cmd;
        public readonly NetState state;
        private readonly Dictionary<string, NetType> netValues = new Dictionary<string, NetType>();

        public NetMessage(string cmd, NetState state = NetState.OK)
        {
            this.cmd = cmd;
            this.state = state;
        }

        public void Add(string key, NetType value)
        {
            netValues[key] = value;
        }

        public void Remove(string key)
        {
            netValues.Remove(key);
        }

        public T Get<T>(string key) where T : NetType
        {
            if (netValues.TryGetValue(key, out var value))
            {
                return value as T;
            }

            return null;
        }

        public NetType Get(string key)
        {
            return Get<NetType>(key);
        }

        public int Serialize(out byte[] bytes)
        {
            var buffer = new BinaryBuffer();

            buffer.Write(cmd);
            buffer.Write((int) state);

            foreach (var value in netValues)
            {
                buffer.Write(value.Key);
                value.Value.WriteByte(buffer);
            }

            bytes = buffer.GetBuffer();
            return buffer.GetCount();
        }

        public static NetMessage Deserialize(byte[] bytes)
        {
            return Deserialize(new BinaryBuffer(bytes));
        }

        public static NetMessage Deserialize(byte[] bytes, int length)
        {
            return Deserialize(new BinaryBuffer(bytes, length));
        }

        public static NetMessage Deserialize(BinaryBuffer buffer)
        {
            var message = new NetMessage(buffer.ReadString(), (NetState) buffer.ReadInt());
            while (buffer.CanRead())
            {
                var key = buffer.ReadString();
                var value = NetType.Read(buffer);
                message.Add(key, value);
            }

            return message;
        }

        public string DString()
        {
            var builder = new System.Text.StringBuilder();
            builder.Append("{cmd: '" + cmd + "', state: " + state + ", msg: {");


            foreach (var value in netValues)
            {
                builder.Append(value.Key + ": " + value.Value.DString() + ", ");
            }

            if (builder[builder.Length - 2] == ',')
            {
                builder.Remove(builder.Length - 2, 2);
            }

            builder.Append("}}");
            return builder.ToString();
        }
    }
}
