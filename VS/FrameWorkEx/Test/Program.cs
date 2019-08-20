using System;

public class Program {
    public static void Main(string[] args) {
        
        NetMessage message = new NetMessage("abcdefg");
        message.Add("int", 4);
        message.Add("array1", new NetArray(1, "abc", 1.2f, (long)10));
        message.Add("array3", new NetArray());
        message.Add("array2", new NetArray(33.3f, new NetArray(88, "in in", 83), "bd"));
        message.Add("float", 3.4f);

        int len = message.Serialize(out var bytes);

        NetMessage message2 = NetMessage.Deserialize(bytes, len);
        Console.WriteLine(message2.DString());

        NetType va = new NetArray(1, 3f, "abc");
    }
}