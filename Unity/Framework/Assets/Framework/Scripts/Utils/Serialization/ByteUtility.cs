using System.Runtime.CompilerServices;

namespace Framework.Serialization
{
    public static class ByteUtility
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe byte ToByte(bool value)
        {
            return *(byte*)&value;
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool GetBit(byte bitField, ushort position)
        {
            return (bitField & (1 << position)) != 0;
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetBit(ref byte bitField, ushort position, bool value)
        {
            bitField = (byte)((bitField & ~(1 << position)) | (ToByte(value) << position));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool GetBit(ushort bitField, ushort position)
        {
            return (bitField & (1 << position)) != 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetBit(ref ushort bitField, ushort position, bool value)
        {
            bitField = (ushort)((bitField & ~(1 << position)) | (ToByte(value) << position));
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool GetBit(uint bitField, ushort position)
        {
            return (bitField & (1 << position)) != 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetBit(ref uint bitField, ushort position, bool value)
        {
            bitField = (uint)((bitField & ~(1 << position)) | ((uint)ToByte(value) << position));
        }
                
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool GetBit(ulong bitField, ushort position)
        {
            return (bitField & (ulong)(1L << position)) != 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetBit(ref ulong bitField, ushort position, bool value)
        {
            bitField = (bitField & (ulong)~(1L << position)) | ((ulong)ToByte(value) << position);
        }
    }
}