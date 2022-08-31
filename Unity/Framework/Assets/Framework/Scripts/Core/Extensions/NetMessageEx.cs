namespace Framework.Core
{
    public static class NetMessageEx
    {
        public static byte GetByte(this NetMessage message, string key)
        {
            return message.Get<NetByte>(key).value;
        }

        public static int GetInt(this NetMessage message, string key)
        {
            return message.Get<NetInt>(key).value;
        }

        public static long GetLong(this NetMessage message, string key)
        {
            return message.Get<NetLong>(key).value;
        }

        public static float GetFloat(this NetMessage message, string key)
        {
            return message.Get<NetFloat>(key).value;
        }

        public static string GetString(this NetMessage message, string key)
        {
            return message.Get<NetString>(key).value;
        }

        public static NetType[] GetArray(this NetMessage message, string key)
        {
            return message.Get<NetArray>(key).values;
        }
    }
}
