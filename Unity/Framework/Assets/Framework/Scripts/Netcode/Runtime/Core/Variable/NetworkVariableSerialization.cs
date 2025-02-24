using System;
using Framework.Serialization;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

namespace Framework.Netcode
{
    public static class NetworkVariableSerialization<T>
    {
        public static INetworkVariableSerializer<T> serializer;
        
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
    
    public class ByteNetworkVariableSerializer : INetworkVariableSerializer<byte>
    {
        public bool IsEquals(ref byte t1, ref byte t2)
        {
            return t1 == t2;
        }
        
        public void Write(BufferWriter writer, ref byte value)
        {
            writer.Write(value);
        }

        public void WriteDelta(BufferWriter writer, ref byte value, ref byte previousValue)
        {
            Write(writer, ref value);
        }

        public void Read(BufferReader reader, ref byte value)
        {
            reader.Read(out value);
        }

        public void ReadDelta(BufferReader reader, ref byte value)
        {
            Read(reader, ref value);
        }

        public void Duplicate(in byte value, ref byte duplicatedValue)
        {
            duplicatedValue = value;
        }
    }

    public class SByteNetworkVariableSerializer : INetworkVariableSerializer<sbyte>
    {
        public bool IsEquals(ref sbyte t1, ref sbyte t2)
        {
            return t1 == t2;
        }

        public void Write(BufferWriter writer, ref sbyte value)
        {
            writer.Write(value);
        }

        public void WriteDelta(BufferWriter writer, ref sbyte value, ref sbyte previousValue)
        {
            Write(writer, ref value);
        }

        public void Read(BufferReader reader, ref sbyte value)
        {
            reader.Read(out value);
        }

        public void ReadDelta(BufferReader reader, ref sbyte value)
        {
            Read(reader, ref value);
        }

        public void Duplicate(in sbyte value, ref sbyte duplicatedValue)
        {
            duplicatedValue = value;
        }
    }
    
    public class ShortNetworkVariableSerializer : INetworkVariableSerializer<short>
    {
        public bool IsEquals(ref short t1, ref short t2)
        {
            return t1 == t2;
        }
        
        public void Write(BufferWriter writer, ref short value)
        {
            writer.Write(value);
        }

        public void WriteDelta(BufferWriter writer, ref short value, ref short previousValue)
        {
            Write(writer, ref value);
        }

        public void Read(BufferReader reader, ref short value)
        {
            reader.Read(out value);
        }

        public void ReadDelta(BufferReader reader, ref short value)
        {
            Read(reader, ref value);
        }

        public void Duplicate(in short value, ref short duplicatedValue)
        {
            duplicatedValue = value;
        }
    }

    public class UShortNetworkVariableSerializer : INetworkVariableSerializer<ushort>
    {
        public bool IsEquals(ref ushort t1, ref ushort t2)
        {
            return t1 == t2;
        }

        public void Write(BufferWriter writer, ref ushort value)
        {
            writer.Write(value);
        }

        public void WriteDelta(BufferWriter writer, ref ushort value, ref ushort previousValue)
        {
            Write(writer, ref value);
        }

        public void Read(BufferReader reader, ref ushort value)
        {
            reader.Read(out value);
        }

        public void ReadDelta(BufferReader reader, ref ushort value)
        {
            Read(reader, ref value);
        }

        public void Duplicate(in ushort value, ref ushort duplicatedValue)
        {
            duplicatedValue = value;
        }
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

    public class LongNetworkVariableSerializer : INetworkVariableSerializer<long>
    {
        public bool IsEquals(ref long t1, ref long t2)
        {
            return t1 == t2;
        }
        
        public void Write(BufferWriter writer, ref long value)
        {
            writer.Write(value);
        }

        public void WriteDelta(BufferWriter writer, ref long value, ref long previousValue)
        {
            Write(writer, ref value);
        }

        public void Read(BufferReader reader, ref long value)
        {
            reader.Read(out value);
        }

        public void ReadDelta(BufferReader reader, ref long value)
        {
            Read(reader, ref value);
        }

        public void Duplicate(in long value, ref long duplicatedValue)
        {
            duplicatedValue = value;
        }
    }

    public class ULongNetworkVariableSerializer : INetworkVariableSerializer<ulong>
    {
        public bool IsEquals(ref ulong t1, ref ulong t2)
        {
            return t1 == t2;
        }

        public void Write(BufferWriter writer, ref ulong value)
        {
            writer.Write(value);
        }

        public void WriteDelta(BufferWriter writer, ref ulong value, ref ulong previousValue)
        {
            Write(writer, ref value);
        }

        public void Read(BufferReader reader, ref ulong value)
        {
            reader.Read(out value);
        }

        public void ReadDelta(BufferReader reader, ref ulong value)
        {
            Read(reader, ref value);
        }

        public void Duplicate(in ulong value, ref ulong duplicatedValue)
        {
            duplicatedValue = value;
        }
    }
    
    public class FloatNetworkVariableSerializer : INetworkVariableSerializer<float>
    {
        public bool IsEquals(ref float t1, ref float t2)
        {
            return NetworkVariableSerializationTypes.Approximately(t1, t2);
        }
        
        public void Write(BufferWriter writer, ref float value)
        {
            writer.Write(value);
        }

        public void WriteDelta(BufferWriter writer, ref float value, ref float previousValue)
        {
            Write(writer, ref value);
        }

        public void Read(BufferReader reader, ref float value)
        {
            reader.Read(out value);
        }

        public void ReadDelta(BufferReader reader, ref float value)
        {
            Read(reader, ref value);
        }

        public void Duplicate(in float value, ref float duplicatedValue)
        {
            duplicatedValue = value;
        }
    }

    public class DoubleNetworkVariableSerializer : INetworkVariableSerializer<double>
    {
        public bool IsEquals(ref double t1, ref double t2)
        {
            return NetworkVariableSerializationTypes.Approximately(t1, t2);
        }

        public void Write(BufferWriter writer, ref double value)
        {
            writer.Write(value);
        }

        public void WriteDelta(BufferWriter writer, ref double value, ref double previousValue)
        {
            Write(writer, ref value);
        }

        public void Read(BufferReader reader, ref double value)
        {
            reader.Read(out value);
        }

        public void ReadDelta(BufferReader reader, ref double value)
        {
            Read(reader, ref value);
        }

        public void Duplicate(in double value, ref double duplicatedValue)
        {
            duplicatedValue = value;
        }
    }
    
    public class DecimalNetworkVariableSerializer : INetworkVariableSerializer<decimal>
    {
        public bool IsEquals(ref decimal t1, ref decimal t2)
        {
            return t1 == t2;
        }
        
        public void Write(BufferWriter writer, ref decimal value)
        {
            writer.Write(value);
        }

        public void WriteDelta(BufferWriter writer, ref decimal value, ref decimal previousValue)
        {
            Write(writer, ref value);
        }

        public void Read(BufferReader reader, ref decimal value)
        {
            reader.Read(out value);
        }

        public void ReadDelta(BufferReader reader, ref decimal value)
        {
            Read(reader, ref value);
        }

        public void Duplicate(in decimal value, ref decimal duplicatedValue)
        {
            duplicatedValue = value;
        }
    }

    public class ChatNetworkVariableSerializer : INetworkVariableSerializer<char>
    {
        public bool IsEquals(ref char t1, ref char t2)
        {
            return t1 == t2;
        }

        public void Write(BufferWriter writer, ref char value)
        {
            writer.Write(value);
        }

        public void WriteDelta(BufferWriter writer, ref char value, ref char previousValue)
        {
            Write(writer, ref value);
        }

        public void Read(BufferReader reader, ref char value)
        {
            reader.Read(out value);
        }

        public void ReadDelta(BufferReader reader, ref char value)
        {
            Read(reader, ref value);
        }

        public void Duplicate(in char value, ref char duplicatedValue)
        {
            duplicatedValue = value;
        }
    }
    
    public class BoolNetworkVariableSerializer : INetworkVariableSerializer<bool>
    {
        public bool IsEquals(ref bool t1, ref bool t2)
        {
            return t1 == t2;
        }

        public void Write(BufferWriter writer, ref bool value)
        {
            writer.Write(value);
        }

        public void WriteDelta(BufferWriter writer, ref bool value, ref bool previousValue)
        {
            Write(writer, ref value);
        }

        public void Read(BufferReader reader, ref bool value)
        {
            reader.Read(out value);
        }

        public void ReadDelta(BufferReader reader, ref bool value)
        {
            Read(reader, ref value);
        }

        public void Duplicate(in bool value, ref bool duplicatedValue)
        {
            duplicatedValue = value;
        }
    }
    
    public class StringNetworkVariableSerializer : INetworkVariableSerializer<string>
    {
        public bool IsEquals(ref string t1, ref string t2)
        {
            return string.Equals(t1, t2, StringComparison.CurrentCulture);
        }

        public void Write(BufferWriter writer, ref string value)
        {
            writer.Write(value);
        }

        public void WriteDelta(BufferWriter writer, ref string value, ref string previousValue)
        {
            Write(writer, ref value);
        }

        public void Read(BufferReader reader, ref string value)
        {
            reader.Read(out value);
        }

        public void ReadDelta(BufferReader reader, ref string value)
        {
            Read(reader, ref value);
        }

        public void Duplicate(in string value, ref string duplicatedValue)
        {
            duplicatedValue = value;
        }
    }

    public class UnmanagedNetworkVariableSerializer<T> : INetworkVariableSerializer<T> where T : unmanaged
    {
        public bool IsEquals(ref T t1, ref T t2)
        {
            return NetworkVariableSerializationTypes.ValueEqualsByMemCmp(ref t1, ref t2);
        }

        public void Write(BufferWriter writer, ref T value)
        {
            writer.Write(value);
        }

        public void WriteDelta(BufferWriter writer, ref T value, ref T previousValue)
        {
            Write(writer, ref value);
        }

        public void Read(BufferReader reader, ref T value)
        {
            reader.Read(out value);
        }

        public void ReadDelta(BufferReader reader, ref T value)
        {
            Read(reader, ref value);
        }

        public void Duplicate(in T value, ref T duplicatedValue)
        {
            duplicatedValue = value;
        }
    }
    
    public static class NetworkVariableSerializationTypes 
    {
        public static unsafe bool ValueEqualsByMemCmp<TValueType>(ref TValueType t1, ref TValueType t2) where TValueType : unmanaged
        {
            var addr1 = UnsafeUtility.AddressOf(ref t1);
            var addr2 = UnsafeUtility.AddressOf(ref t2);
            return UnsafeUtility.MemCmp(addr1, addr2, sizeof(TValueType)) == 0;
        }

        public static bool Approximately(float a, float b)
        {
            return Math.Abs(b - a) < Math.Max(1E-06f * Math.Max(Math.Abs(a), Math.Abs(b)), Mathf.Epsilon * 8f);
        }
        
        public static bool Approximately(double a, double b)
        {
            return Math.Abs(b - a) < Math.Max(1E-06d * Math.Max(Math.Abs(a), Math.Abs(b)), Mathf.Epsilon * 8d);
        }
    }
}