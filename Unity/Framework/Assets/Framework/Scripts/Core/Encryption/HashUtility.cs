using System.Collections.Generic;
using System.Text;

namespace Framework.Core
{
    public static class HashUtility
    {
        public static string ToString(IEnumerable<byte> data)
        {
            var sb = new StringBuilder();
            foreach (var t in data)
            {
                sb.Append($"{t:x2}");
            }

            return sb.ToString();
        }
    }
}