using Framework.Serialization;
using Unity.Collections;
using UnityEngine;

namespace Examples
{
    public class BufferTest : MonoBehaviour
    {
        private void Start()
        {
            using var writer = new BufferWriter(10);
            writer.Write(1);
            var a1 = new int[5];
            a1[0] = 3;
            a1[1] = 10;
            a1[2] = 100;
            a1[3] = 7;
            a1[4] = 6;

            using var nar = new NativeArray<int>(a1, Allocator.Temp);
            var s1 = new Ray2D[2];
            writer.Write(s1);
            writer.Write(a1, 3, 1);
            writer.Write("abc");
            writer.Write(nar);
            writer.Write((byte)99);


            using var reader = new BufferReader(writer.ToArray());
            reader.Read(out int a);
            reader.Read(out s1);
            reader.Read(out int[] b);
            reader.Read(out string s);
            reader.Read(out NativeArray<int> nr1, Allocator.Temp);
            reader.Read(out byte c);
        }
    }
}