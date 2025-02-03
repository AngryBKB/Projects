using Framework.Serialization;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

namespace Framework.Netcode
{
    public static class NetworkVariableSerialization<T>
    {
        internal static INetworkVariableSerializer<T> serializer;
        
        public static bool IsEquals(ref T t1, ref T t2)
        {
            return serializer.IsEquals(ref t1, ref t2);
        }

        public static void Write(BufferWriter writer, ref T value)
        {
            serializer.Write(writer, ref value);
        }

        public static void WriteDelta(BufferWriter writer, ref T value, ref T previousValue)
        {
            serializer.WriteDelta(writer, ref value, ref previousValue);
        }
        
        public static void Read(BufferReader reader, ref T value)
        {
            serializer.Read(reader, ref value);
        }

        public static void ReadDelta(BufferReader reader, ref T value)
        {
            serializer.ReadDelta(reader, ref value);
        }

        // public static void Duplicate(in T value, ref T duplicatedValue)
        // {
        //     serializer.Duplicate(in value, ref duplicatedValue);
        // }

        public static void Release(in T value)
        {
            
        }
    }

    public interface INetworkVariableSerializer<T>
    {
        bool IsEquals(ref T t1, ref T t2);
        void Write(BufferWriter writer, ref T value);
        void WriteDelta(BufferWriter writer, ref T value, ref T previousValue);
        void Read(BufferReader reader, ref T value);
        void ReadDelta(BufferReader reader, ref T value);
        void Duplicate(in T value, ref T duplicatedValue);
    }

    public class IntNetworkVariableSerializer : INetworkVariableSerializer<int>
    {
        public bool IsEquals(ref int t1, ref int t2)
        {
            return t1 == t2;
        }
        
        public void Write(BufferWriter writer, ref int value)
        {
            writer.Write(value);
        }

        public void WriteDelta(BufferWriter writer, ref int value, ref int previousValue)
        {
            Write(writer, ref value);
        }

        public void Read(BufferReader reader, ref int value)
        {
            reader.Read(out value);
        }

        public void ReadDelta(BufferReader reader, ref int value)
        {
            Read(reader, ref value);
        }

        public void Duplicate(in int value, ref int duplicatedValue)
        {
            duplicatedValue = value;
        }
    }

    public class UIntNetworkVariableSerializer : INetworkVariableSerializer<uint>
    {
        public bool IsEquals(ref uint t1, ref uint t2)
        {
            return t1 == t2;
        }

        public void Write(BufferWriter writer, ref uint value)
        {
            writer.Write(value);
        }

        public void WriteDelta(BufferWriter writer, ref uint value, ref uint previousValue)
        {
            Write(writer, ref value);
        }

        public void Read(BufferReader reader, ref uint value)
        {
            reader.Read(out value);
        }

        public void ReadDelta(BufferReader reader, ref uint value)
        {
            Read(reader, ref value);
        }

        public void Duplicate(in uint value, ref uint duplicatedValue)
        {
            duplicatedValue = value;
        }
    }

    public class UnmanagedNetworkVariableSerializer<T> : INetworkVariableSerializer<int> where T : unmanaged
    {
        public bool IsEquals(ref int t1, ref int t2)
        {
            return NetworkVariableSerializationTypes.ValueEqualsByMemcpy(ref t1, ref t2);
        }

        public void Write(BufferWriter writer, ref int value)
        {
            writer.Write(value);
        }

        public void WriteDelta(BufferWriter writer, ref int value, ref int previousValue)
        {
            Write(writer, ref value);
        }

        public void Read(BufferReader reader, ref int value)
        {
            reader.Read(out value);
        }

        public void ReadDelta(BufferReader reader, ref int value)
        {
            Read(reader, ref value);
        }

        public void Duplicate(in int value, ref int duplicatedValue)
        {
            duplicatedValue = value;
        }
    }
    
    public static class NetworkVariableSerializationTypes 
    {
//         [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
// #if UNITY_EDITOR
//         [UnityEditor.InitializeOnLoadMethod]
// #endif
        internal static void InitializeSerializations()
        {
            NetworkVariableSerialization<int>.serializer = new IntNetworkVariableSerializer();
            NetworkVariableSerialization<uint>.serializer = new UIntNetworkVariableSerializer();
        }
        
        public static unsafe bool ValueEqualsByMemcpy<TValueType>(ref TValueType t1, ref TValueType t2) where TValueType : unmanaged
        {
            var addr1 = UnsafeUtility.AddressOf(ref t1);
            var addr2 = UnsafeUtility.AddressOf(ref t2);
            return UnsafeUtility.MemCmp(addr1, addr2, sizeof(TValueType)) == 0;
        }
    }
}