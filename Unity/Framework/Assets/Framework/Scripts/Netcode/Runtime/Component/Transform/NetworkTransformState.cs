using System.Runtime.CompilerServices;
using Framework.Serialization;

namespace Framework.Netcode
{
    internal struct NetworkTransformState
    {
        private uint bitField;
        public float positionX;
        public float positionY;
        public float positionZ;
        
        private const ushort PositionXBit = 1;
        private const ushort PositionYBit = 2;
        private const ushort PositionZBit = 3;

        public bool hasPosition
        {
            get
            {
                return hasPositionX || hasPositionY || hasPositionZ;
            }
        }
        
        public bool hasPositionX
        {
            get { return GetBit(PositionXBit); }
            set { SetBit(PositionXBit, value); }
        }
        
        public bool hasPositionY
        {
            get { return GetBit(PositionYBit); }
            set { SetBit(PositionYBit, value); }
        }
        
        public bool hasPositionZ
        {
            get { return GetBit(PositionZBit); }
            set { SetBit(PositionZBit, value); }
        }
        
        public void Serialize(ref BufferWriter writer)
        {
            writer.Write(bitField);
            if (hasPositionY)
            {
                writer.Write(positionX);
            }

            if (hasPositionY)
            {
                writer.Write(positionY);
            }

            if (hasPositionZ)
            {
                writer.Write(positionZ);
            }
        }

        public void Deserialize(ref BufferReader reader)
        {
            reader.Read(out bitField);
            if (hasPositionX)
            {
                reader.Read(out positionX);
            }

            if (hasPositionY)
            {
                reader.Read(out positionY);
            }

            if (hasPositionZ)
            {
                reader.Read(out positionZ);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private bool GetBit(ushort position)
        {
            return ByteUtility.GetBit(bitField, position);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void SetBit(ushort position, bool value)
        {
            ByteUtility.SetBit(ref bitField, position, value);
        }
    }
}