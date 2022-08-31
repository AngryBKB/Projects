namespace Framework.Core
{
    public class NetString : NetType
    {
        public override byte tag => NetTag.STRING;
        public string value { get; private set; }

        public NetString()
        {
        }

        public NetString(string value)
        {
            this.value = value;
        }

        public static implicit operator NetString(string value)
        {
            return new NetString(value);
        }

        public override void WriteByte(BinaryBuffer buffer)
        {
            buffer.Write(tag);
            buffer.Write(value);
        }

        protected override void ReadByte(BinaryBuffer buffer)
        {
            value = buffer.ReadString();
        }

        public override string DString()
        {
            return $"'{value}'";
        }
    }
}
