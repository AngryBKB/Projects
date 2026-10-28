using System.Runtime.CompilerServices;
using System.Text;
using Framework.Pool;

namespace Framework.Core
{
    public static class StringUtility
    {
        private static readonly string[] integers = new string[]
        {
            "0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
            "10", "11", "12", "13", "14", "15", "16", "17", "18", "19",
            "20", "21", "22", "23", "24", "25", "26", "27", "28", "29",
            "30", "31", "32", "33", "34", "35", "36", "37", "38", "39",
            "40", "41", "42", "43", "44", "45", "46", "47", "48", "49",
            "50", "51", "52", "53", "54", "55", "56", "57", "58", "59",
            "60", "61", "62", "63", "64", "65", "66", "67", "68", "69",
            "70", "71", "72", "73", "74", "75", "76", "77", "78", "79",
            "80", "81", "82", "83", "84", "85", "86", "87", "88", "89",
            "90", "91", "92", "93", "94", "95", "96", "97", "98", "99",
        };

        
        [JetBrains.Annotations.StringFormatMethod("format")]
        public static string Format(string format, object arg0)
        {
            using var stringBuilder = StringBuilderEx.Get();
            stringBuilder.AppendFormat(format, arg0);
            var value = stringBuilder.ToString();
            return value;
        }
        
        [JetBrains.Annotations.StringFormatMethod("format")]
        public static string Format(string format, object arg0, object arg1)
        {
            using var stringBuilder = StringBuilderEx.Get();
            stringBuilder.AppendFormat(format, arg0, arg1);
            var value = stringBuilder.ToString();
            return value;
        }
        
        [JetBrains.Annotations.StringFormatMethod("format")]
        public static string Format(string format, object arg0, object arg1, object arg2)
        {
            using var stringBuilder = StringBuilderEx.Get();
            stringBuilder.AppendFormat(format, arg0, arg1, arg2);
            var value = stringBuilder.ToString();
            return value;
        }
        
        [JetBrains.Annotations.StringFormatMethod("format")]
        public static string Format(string format, params object[] args)
        {
            using var stringBuilder = StringBuilderEx.Get();
            stringBuilder.AppendFormat(format, args);
            var value = stringBuilder.ToString();
            return value;   
        }

        [MethodImpl((MethodImplOptions)256)]
        public static string ToString(int value)
        {
            if (value >= 0 && value < integers.Length)
            {
                return integers[value];
            }

            return value.ToString();
        }

        [MethodImpl((MethodImplOptions)256)]
        public static string ToString(uint value)
        {
            if (value < integers.Length)
            {
                return integers[value];
            }

            return value.ToString();
        }

        [MethodImpl((MethodImplOptions)256)]
        public static string ToString(long value)
        {
            if (value >= 0 && value < integers.Length)
            {
                return integers[value];
            }

            return value.ToString();
        }

        [MethodImpl((MethodImplOptions)256)]
        public static string ToString(ulong value)
        {
            if ((uint)value < integers.Length)
            {
                return integers[value];
            }

            return value.ToString();
        }
    }
}