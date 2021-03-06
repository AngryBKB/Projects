namespace Framework.Core
{
    public class NetInt : NetType
    {
        public override byte tag => NetTag.INT;
        public int value { get; private set; }

        public NetInt()
        {
        }

        public NetInt(int value)
        {
            this.value = value;
        }

        public static implicit operator NetInt(int value)
        {
            return new NetInt(value);
        }

        public override void WriteByte(BinaryBuffer buffer)
        {
            buffer.Write(tag);
            buffer.Write(value);
        }

        protected override void ReadByte(BinaryBuffer buffer)
        {
            value = buffer.ReadInt();
        }

        public override string DString()
        {
            return value.ToString();
        }
    }
}
