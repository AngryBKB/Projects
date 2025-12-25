#if UNITY_EDITOR || NETCODE_DEBUG

using System.Collections.Generic;
using System.Text;

namespace Framework.Netcode
{
    public static class NetworkDebug
    {
        private static readonly Dictionary<string, object> debugValues = new Dictionary<string, object>();

        public static void SetValue(string key, object value)
        {
            debugValues[key] = value;
        }

        public static void ClearValues()
        {
            debugValues.Clear();
        }

        public static void ToString(StringBuilder stringBuilder)
        {
            if (debugValues.Count == 0)
            {
                return;
            }
            
            foreach (var (key, value) in debugValues)
            {
                stringBuilder.AppendFormat("{0}: {1}\n", key, value);
            }
            
            stringBuilder.Remove(stringBuilder.Length - 1, 1);
        }
    }
}

#endif