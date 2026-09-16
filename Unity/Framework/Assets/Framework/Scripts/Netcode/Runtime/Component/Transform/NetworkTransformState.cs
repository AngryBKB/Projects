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
        private const ushort RotationBit = 2;
        private const ushort ScaleBit = 3;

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
                writer.Write(rotation);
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
                reader.Read(out rotation);
                rotation.Normalize();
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

        /// <summary>
        /// 把增量快照合并进当前状态：只覆盖包里带了的分量，未出现的 flag/数值保持原值。
        /// </summary>
        public void Merge(in NetworkTransformState incoming)
        {
            tick = incoming.tick;
            isTeleportingNextFrame = incoming.isTeleportingNextFrame;

            if (incoming.hasPosition)
            {
                hasPosition = true;
                position = incoming.position;
            }

            if (incoming.hasRotation)
            {
                hasRotation = true;
                rotation = incoming.rotation;
            }

            if (incoming.hasScale)
            {
                hasScale = true;
                scale = incoming.scale;
            }
        }
    }
}