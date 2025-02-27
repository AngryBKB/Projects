using System.Runtime.CompilerServices;
using Framework.Serialization;
using UnityEngine;

namespace Framework.Netcode
{
    internal struct NetworkTransformState
    {
        public int tick;
        public bool isTeleportingNextFrame;
        private uint bitField;
        public Vector3 position;
        public Quaternion rotation;
        public Vector3 scale;

        public bool isDirty;
        private const ushort PositionBit = 1;
        private const ushort RotationBit = 4;
        private const ushort ScaleBit = 7;

        public bool hasTransform
        {
            get
            {
                return hasPosition || hasRotation || hasScale;
            }
        }
        
        public bool hasPosition
        {
            get { return GetBit(PositionBit); }
            set { SetBit(PositionBit, value); }
        }
        
        public bool hasRotation
        {
            get { return GetBit(RotationBit); }
            set { SetBit(RotationBit, value); }
        }
        
        public bool hasScale
        {
            get { return GetBit(ScaleBit); }
            set { SetBit(ScaleBit, value); }
        }
        
        public void Serialize(ref BufferWriter writer)
        {
            writer.Write(tick);
            writer.Write(isTeleportingNextFrame);
            writer.Write(bitField);
            if (hasPosition)
            {
                writer.Write(position);
            }

            if (hasRotation)
            {
                writer.Write(rotation.eulerAngles);
            }
            
            if (hasScale)
            {
                writer.Write(scale);
            }
        }

        public void Deserialize(ref BufferReader reader)
        {
            reader.Read(out tick);
            reader.Read(out isTeleportingNextFrame);
            reader.Read(out bitField);
            if (hasPosition)
            {
                reader.Read(out position);
            }

            if (hasRotation)
            {
                reader.Read(out Vector3 eulerAngles);
                rotation = Quaternion.Euler(eulerAngles);
            }
            
            if (hasScale)
            {
                reader.Read(out scale);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private bool GetBit(ushort flag)
        {
            return ByteUtility.GetBit(bitField, flag);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void SetBit(ushort flag, bool value)
        {
            ByteUtility.SetBit(ref bitField, flag, value);
        }

        public void ClearForNextTick()
        {
            bitField = 0;
            isDirty = false;
        }
    }
}