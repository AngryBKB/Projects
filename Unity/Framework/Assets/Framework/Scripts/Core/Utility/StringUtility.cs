using System.Text;

namespace Framework.Core
{
    public static class StringUtility
    {
        private static StringBuilder stringBuilder = new StringBuilder(1024);

        public static string Concat(string s1, string s2)
        {
            stringBuilder.Clear();
            stringBuilder.Append(s1);
            stringBuilder.Append(s2);
            
            return stringBuilder.ToString();
        }
        
        public static string Concat(string s1, string s2, string s3)
        {
            stringBuilder.Clear();
            stringBuilder.Append(s1);
            stringBuilder.Append(s2);
            stringBuilder.Append(s3);
            
            return stringBuilder.ToString();
        }
        
        public static string Concat(string s1, string s2, string s3, string s4)
        {
            stringBuilder.Clear();
            stringBuilder.Append(s1);
            stringBuilder.Append(s2);
            stringBuilder.Append(s3);
            stringBuilder.Append(s4);
            
            return stringBuilder.ToString();
        }
        
        public static string Concat(string s1, string s2, string s3, string s4, string s5)
        {
            stringBuilder.Clear();
            stringBuilder.Append(s1);
            stringBuilder.Append(s2);
            stringBuilder.Append(s3);
            stringBuilder.Append(s4);
            stringBuilder.Append(s5);
            
            return stringBuilder.ToString();
        }

        public static string Concat(params string[] ss)
        {
            stringBuilder.Clear();
            if (ss != null && ss.Length > 0)
            {
                foreach (var s in ss)
                {
                    stringBuilder.Append(s);
                }
            }

            return stringBuilder.ToString();
        }
    }
}