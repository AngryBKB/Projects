namespace Framework.Core
{
    public class NetByte : NetType
    {
        public override byte tag => NetTag.BYTE;

        public byte value { get; private set; }

        public NetByte()
        {
        }

        public NetByte(byte value)
        {
            this.value = value;
        }

        public static implicit operator NetByte(byte value)
        {
            return new NetByte(value);
        }

        public override void WriteByte(BinaryBuffer buffer)
        {
            buffer.Write(tag);
            buffer.Write(value);
        }

        protected override void ReadByte(BinaryBuffer buffer)
        {
            value = buffer.ReadByte();
        }

        public override string DString()
        {
            return value.ToString();
        }
    }
}
