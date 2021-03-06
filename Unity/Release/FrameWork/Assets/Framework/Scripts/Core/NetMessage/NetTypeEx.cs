namespace Framework.Core
{
    public static class NetTypeEx
    {
        public static byte GetByte(this NetType netType)
        {
            return ((NetByte) netType).value;
        }

        public static int GetInt(this NetType netType)
        {
            return ((NetInt) netType).value;
        }

        public static float GetFloat(this NetType netType)
        {
            return ((NetFloat) netType).value;
        }

        public static long GetLong(this NetType netType)
        {
            return ((NetLong) netType).value;
        }

        public static string GetString(this NetType netType)
        {
            return ((NetString) netType).value;
        }

        public static NetType[] GetArray(this NetType netType)
        {
            return ((NetArray) netType).values;
        }
    }
}