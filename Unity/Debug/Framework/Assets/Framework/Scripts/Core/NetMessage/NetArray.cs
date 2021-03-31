namespace Framework.Core
{
    public class NetArray : NetType
    {
        public override byte tag => NetTag.ARRAY;

        public NetType[] values { get; private set; }

        public NetArray(params NetType[] values)
        {
            this.values = values;
        }

        public override void WriteByte(BinaryBuffer buffer)
        {
            buffer.Write(tag);
            buffer.Write(values.Length);

            foreach (var value in values)
            {
                value.WriteByte(buffer);
            }
        }

        protected override void ReadByte(BinaryBuffer buffer)
        {
            var length = buffer.ReadInt();
            values = new NetType[length];
            for (var i = 0; i < length; i++)
            {
                values[i] = Read(buffer);
            }
        }

        public override string DString()
        {
            var builder = new System.Text.StringBuilder();
            builder.Append("[");

            foreach (var value in values)
            {
                builder.Append(value.DString() + ", ");
            }

            if (builder.Length > 2 && builder[builder.Length - 2] == ',')
            {
                builder.Remove(builder.Length - 2, 2);
            }

            builder.Append("]");
            return builder.ToString();
        }
    }
}
