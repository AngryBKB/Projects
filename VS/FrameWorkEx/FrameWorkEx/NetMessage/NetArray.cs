public class NetArray : NetType {
    public override byte tag => NetTag.ARRAY;
    
    public NetType[] values { get; private set; }

    public NetArray() {
        
    }

    public NetArray(NetType[] values) {
        this.values = values;
    }
    
    public override void WriteByte(BinaryBuffer buffer) {
        buffer.Write(tag);
        if (values == null) {
            buffer.Write(0);
        }
        else {
            buffer.Write(values.Length);
            foreach (var value in values) {
                value.WriteByte(buffer);
            }
        }
    }

    protected override void ReadByte(BinaryBuffer buffer) {
        int length = buffer.ReadInt();
        values = new NetType[length];
        for (int i = 0; i < length; i++) {
            values[i] = Read(buffer);
        }
    }

    public override string DString() {
        if (values == null) {
            return "[ ]";
        }
        
        System.Text.StringBuilder builder = new System.Text.StringBuilder();
        builder.Append("[");

        foreach (var value in values) {
            builder.Append(value.DString());
            builder.Append(", ");
        }
        
        if (builder[builder.Length - 2] == ',') {
            builder.Remove(builder.Length - 2, 2);
        }
        
        builder.Append("]");
        return builder.ToString();
    }
}