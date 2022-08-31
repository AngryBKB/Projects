using System.Globalization;

namespace Framework.Core
{
    public class NetFloat : NetType
    {
        public override byte tag => NetTag.FLOAT;

        public float value { get; private set; }

        public NetFloat()
        {
        }

        public NetFloat(float value)
        {
            this.value = value;
        }

        public static implicit operator NetFloat(float value)
        {
            return new NetFloat(value);
        }

        public override void WriteByte(BinaryBuffer buffer)
        {
            buffer.Write(tag);
            buffer.Write(value);
        }

        protected override void ReadByte(BinaryBuffer buffer)
        {
            value = buffer.ReadFloat();
        }

        public override string DString()
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }
    }
}
