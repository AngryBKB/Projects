namespace Framework.Core
{
    public class NetLong : NetType
    {
        public override byte tag => NetTag.LONG;

        public long value { get; private set; }

        public NetLong()
        {
        }

        public NetLong(long value)
        {
            this.value = value;
        }

        public static implicit operator NetLong(long value)
        {
            return new NetLong(value);
        }

        public override void WriteByte(BinaryBuffer buffer)
        {
            buffer.Write(tag);
            buffer.Write(value);
        }

        protected override void ReadByte(BinaryBuffer buffer)
        {
            value = buffer.ReadLong();
        }

        public override string DString()
        {
            return value.ToString();
        }
    }
}
