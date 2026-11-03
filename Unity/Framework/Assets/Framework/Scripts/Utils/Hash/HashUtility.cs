using System.Text;

namespace Framework.Hash
{
    public static class HashUtility
    {
        private static readonly StringBuilder sb = new StringBuilder();
    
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
            if (bytes == null)
            {
                return string.Empty;
            }

            sb.Clear();
            foreach (var t in bytes)
            {
                sb.AppendFormat("{0:x2}", t);
            }

            return sb.ToString();
        }
    }
}
