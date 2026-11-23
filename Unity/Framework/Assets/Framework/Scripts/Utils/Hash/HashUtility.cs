namespace Framework.Hash
{
    public static class HashUtility
    {
        private const string HexChars = "0123456789abcdef";
    
        public static int Hash32(long value)
        {
            unchecked
            {
                var x = (ulong)value;
                x ^= x >> 33;
                x *= 0xff51afd7ed558ccdUL;
                x ^= x >> 33;
                x *= 0xc4ceb9fe1a85ec53UL;
                x ^= x >> 33;
                return (int)x;
            }
        }

        public static string ToString(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0)
            {
                return string.Empty;
            }

            var chars = new char[bytes.Length * 2];
            for (var i = 0; i < bytes.Length; i++)
            {
                var b = bytes[i];
                chars[i * 2] = HexChars[b >> 4];
                chars[i * 2 + 1] = HexChars[b & 0xF];
            }

            return new string(chars);
        }
    }
}
