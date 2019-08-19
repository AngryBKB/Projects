public class NetArray : NetType {
    public override byte tag => NetTag.ARRAY;
    
    public NetType[] value { get; private set; }

    public NetArray() {
        
    }

    public NetArray(NetType[] value) {
        this.value = value;
    }
    
    public override void WriteByte(BinaryBuffer buffer) {
        buffer.Write(tag);
        buffer.Write(value.Length);
        foreach (var v in value) {
            v.WriteByte(buffer);
        }
    }

    protected override void ReadByte(BinaryBuffer buffer) {
        int length = buffer.ReadInt();
        value = new NetType[length];
        for (int i = 0; i < length; i++) {
            value[i] = NetType.Read(buffer);
        }
    }
}