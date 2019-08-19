using System;

public class Program {
    public static void Main(string[] args) {
        
        NetMessage message = new NetMessage("abcdefg");
        message.Add("int", 4);
        message.Add("array1", new NetArray(new NetType[] {1, "abc", 1.2f, (long)10 }));
        message.Add("array2", new NetArray());
        message.Add("float", 3.4f);

        int len = message.Serialize(out var bytes);

        NetMessage message2 = NetMessage.Deserialize(bytes, len);
        Console.WriteLine(message.DString());
    }
}