using System.Globalization;

public class NetFloat : NetType {
    public override byte tag => NetTag.FLAOT;
    
    public float value { get; private set; }

    public NetFloat() {
        
    }

    public NetFloat(float value) {
        this.value = value;
    }
    
    public override void WriteByte(BinaryBuffer buffer) {
        buffer.Write(tag);
        buffer.Write(value);
    }

    protected override void ReadByte(BinaryBuffer buffer) {
        value = buffer.ReadFloat();
    }

    public override string DString() {
        return value.ToString(CultureInfo.InvariantCulture);
    }
}