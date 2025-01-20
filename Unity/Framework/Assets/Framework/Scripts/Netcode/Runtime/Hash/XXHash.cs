using System;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.Cryptography;
using MD5 = System.Security.Cryptography.MD5;

namespace Framework.Netcode
{
    internal static class XXHash
    {
        public static readonly MD5 md5 = MD5.Create();
        public static readonly CRC32Algorithm crc32 = new CRC32Algorithm();
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint Hash32(byte[] input, int offset, int length)
        {
            var hash = crc32.ComputeHash(input, offset, length);
            return ToInt(hash);
        }

        private static uint ToInt(byte[] bytes)
        {
            uint value = 0;
            for (var i = 0; i < 4; i++)
            {
                value = (value << 8) + bytes[i];
            }

            return value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ulong Hash64(byte[] input, int offset, int length)
        {
            var hash = md5.ComputeHash(input, offset, length);
            return ToLong(hash);
        }
        
        private static uint ToLong(byte[] bytes)
        {
            uint value = 0;
            for (var i = 0; i < 4; i++)
            {
                value = (value << 8) + bytes[i];
            }

            return value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint Hash32(this byte[] buffer)
        {
            return Hash32(buffer, 0, buffer.Length);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint Hash32(this string text)
        {
            var bytes = Encoding.UTF8.GetBytes(text);
            return Hash32(bytes);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint Hash32(this Type type)
        {
            return Hash32(type.FullName);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint Hash32<T>()
        {
            return Hash32(typeof(T));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ulong Hash64(this byte[] buffer)
        {
            return Hash64(buffer, 0, buffer.Length);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ulong Hash64(this string text)
        {
            var bytes = Encoding.UTF8.GetBytes(text);
            return Hash64(bytes);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ulong Hash64(this Type type)
        {
            return Hash64(type.FullName);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ulong Hash64<T>()
        {
            return Hash64(typeof(T));
        }
    }
}
