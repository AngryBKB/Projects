public static class NetMessageEx {
    public static int GetInt(this NetMessage messsage, string key) {
        return messsage.Get<NetInt>(key).value;
    }
    
    public static long GetLong(this NetMessage messsage, string key) {
        return messsage.Get<NetLong>(key).value;
    }
    
    public static float GetFloat(this NetMessage messsage, string key) {
        return messsage.Get<NetFloat>(key).value;
    }
    
    public static string GetString(this NetMessage messsage, string key) {
        return messsage.Get<NetString>(key).value;
    }
    
    public static NetType[] GetArray(this NetMessage messsage, string key) {
        return messsage.Get<NetArray>(key).values;
    }
}