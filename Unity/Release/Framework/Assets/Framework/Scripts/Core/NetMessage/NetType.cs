using UnityEngine;

namespace Framework.Core
{
    public abstract class NetType
    {
        public abstract byte tag { get; }

        public abstract void WriteByte(BinaryBuffer buffer);

        protected abstract void ReadByte(BinaryBuffer buffer);

        public abstract string DString();

        public static implicit operator NetType(byte value)
        {
            return (NetByte) value;
        }

        public static implicit operator NetType(int value)
        {
            return (NetInt) value;
        }

        public static implicit operator NetType(float value)
        {
            return (NetFloat) value;
        }

        public static implicit operator NetType(long value)
        {
            return (NetLong) value;
        }

        public static implicit operator NetType(string value)
        {
            return (NetString) value;
        }

        public static NetType Read(BinaryBuffer buffer)
        {
            NetType value;

            var tag = buffer.ReadByte();
            switch (tag)
            {
                case NetTag.BYTE:
                    value = new NetByte();
                    break;
                case NetTag.INT:
                    value = new NetInt();
                    break;
                case NetTag.LONG:
                    value = new NetLong();
                    break;
                case NetTag.FLOAT:
                    value = new NetFloat();
                    break;
                case NetTag.STRING:
                    value = new NetString();
                    break;
                case NetTag.ARRAY:
                    value = new NetArray();
                    break;
                default:
                    Debug.LogError($"[NetType:Read] unknown net type({tag})");
                    return null;
            }

            value.ReadByte(buffer);
            return value;
        }
    }
}