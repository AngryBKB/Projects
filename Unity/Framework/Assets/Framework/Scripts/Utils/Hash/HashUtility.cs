using System.Text;

namespace Framework.Hash
{
    public static class HashUtility
    {
        private static readonly StringBuilder sb = new StringBuilder();
    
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
