public abstract class NetType {
    public abstract byte tag { get;}
    
    public abstract void WriteByte(BinaryBuffer buffer);

    protected abstract void ReadByte(BinaryBuffer buffer);
    
    public static NetType Read(BinaryBuffer buffer) {
        NetType value;
        
        var tag = buffer.ReadByte();
        switch (tag) {
            case NetTag.INT:
                value = new NetInt();
                break;
            case NetTag.LONG:
                value = new NetLong();
                break;
            case NetTag.FLAOT:
                value = new NetFloat();
                break;
            case NetTag.STRING:
                value = new NetString();
                break;
            case NetTag.ARRAY:
                value = new NetArray();
                break;
            default:
                return null;
        }

        value.ReadByte(buffer);
        return value;
    }
}