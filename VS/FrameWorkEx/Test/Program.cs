using System;

public class Program {
    public static void Main() {
        
        // var message = new NetMessage("abcdefg");
        // message.Add("int", 4);
        // message.Add("array1", new NetArray(1, "abc", 1.2f, (long)10));
        // message.Add("array3", new NetArray());
        // message.Add("array2", new NetArray(33.3f, new NetArray(88, "in in", 83), "bd"));
        // message.Add("float", 3.4f);
        //
        // var len = message.Serialize(out var bytes);
        //
        // var message2 = NetMessage.Deserialize(bytes, len);
        // Console.WriteLine(message2.DString());
        //
        // var va = new NetArray(1, 3f, "abc");

//        var buffer = new BinaryBuffer();
//        buffer.Write("abc");
//        buffer.Write(10);
//        buffer.Write('z');
//        buffer.Write("cba");
//        buffer.Write((string)null);
//        buffer.Write((uint)10);
//
//        buffer.position = 0;
//        Console.WriteLine(buffer.ReadString());
//        Console.WriteLine(buffer.ReadInt());
//        Console.WriteLine(buffer.ReadChar());
//        Console.WriteLine(buffer.ReadString());
//        Console.WriteLine(buffer.ReadString().Length);
//        Console.WriteLine(buffer.ReadUInt());
            
        var min = new MinHeap<TestClass, int>(t => t.value, 1);
        var t1 = new TestClass(5);
        var t2 = new TestClass(7);
        var t3 = new TestClass(1);
        var t4 = new TestClass(3);
        var t5 = new TestClass(16);
        var t6 = new TestClass(9);

        min.Push(t1);
        min.Push(t2);
        min.Push(t3);
        min.Push(t4);
        min.Push(t5);
        min.Push(t6);

        foreach (var testClass in min) {
            Console.WriteLine(testClass);
        }

        Console.WriteLine("---");
        
        while (!min.empty) {
            var t = min.Pop();
            Console.WriteLine(t);
        }
    }

    public class TestClass {
        public readonly int value;

        public TestClass(int value) {
            this.value = value;
        }

        public override string ToString() {
            return $"{value}";
        }
    }
}