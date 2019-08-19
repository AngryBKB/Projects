public class NetLong : NetType {
    public override byte tag => NetTag.LONG;
    
    public long value { get; private set; }

    public NetLong() {
        
    }

    public NetLong(long value) {
        this.value = value;
    }
    
    public override void WriteByte(BinaryBuffer buffer) {
        buffer.Write(tag);
        buffer.Write(value);
    }

    protected override void ReadByte(BinaryBuffer buffer) {
        value = buffer.ReadLong();
    }
}