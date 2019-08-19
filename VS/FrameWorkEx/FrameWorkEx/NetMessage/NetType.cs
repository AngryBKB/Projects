public abstract class NetType {
    public abstract byte tag { get;}
    
    public abstract void WriteByte(BinaryBuffer buffer);

    protected abstract void ReadByte(BinaryBuffer buffer);

    public abstract string DString();

    public static implicit operator NetType(int value) {
        return new NetInt(value);
    }

    public static implicit operator NetType(long value) {
        return new NetLong(value);
    }
    
    public static implicit operator NetType(float value) {
        return new NetFloat(value);
    }
    
    public static implicit operator NetType(string value) {
        return new NetString(value);
    }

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
                Log.Error($"[NetType:Read] unknown net type({tag})");
                return null;
        }

        value.ReadByte(buffer);
        return value;
    }
}