using System.Collections.Generic;

public class NetMessage {
    public readonly string cmd;
    private readonly Dictionary<string, NetType> netValues = new Dictionary<string, NetType>();

    public NetMessage(string cmd) {
        this.cmd = cmd;
    }
    
    public void Add(string key, NetType value) {
        netValues[key] = value;
    }

    public void Remove(string key) {
        netValues.Remove(key);
    }

    public T Get<T>(string key) where T : NetType {
        if (netValues.TryGetValue(key, out var value)) {
            return value as T;
        }

        return null;
    }

    public NetType Get(string key) {
        return Get<NetType>(key);
    }
    
    public int Serialize(out byte[] bytes) {
        BinaryBuffer buffer = new BinaryBuffer();

        buffer.Write(cmd);
        foreach (var value in netValues) {
            buffer.Write(value.Key);
            value.Value.WriteByte(buffer);
        }

        bytes = buffer.buffer;
        return buffer.count;
    }

    public static NetMessage Deserialize(byte[] bytes) {
        return Deserialize(new BinaryBuffer(bytes));
    }

    public static NetMessage Deserialize(byte[] bytes, int legth) {
        return Deserialize(new BinaryBuffer(bytes, legth));
    }

    public static NetMessage Deserialize(BinaryBuffer buffer) {
        NetMessage message = new NetMessage(buffer.ReadString());
        while (buffer.CanRead()) {
            string key = buffer.ReadString();
            NetType value = NetType.Read(buffer);
            message.Add(key, value);
        }

        return message;
    }
}