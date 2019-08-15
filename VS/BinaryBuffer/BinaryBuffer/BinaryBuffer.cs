using System;
using System.Text;
using UnityEngine;

public class BinaryBuffer {
    private int position;
    public byte[] buffer { get; private set; }
    
    public int count { get; private set; }

    public int Position {
        get => position;
        set {
            CheckRange(value - position);
            position = value;
            if (position > count) {
                count = position;
            }
        }
    }

    public BinaryBuffer(int capacity = 128) {
        count = 0;
        position = 0;
        buffer = new byte[capacity];
    }

    public BinaryBuffer(byte[] bytes) {
        if (bytes == null) {
            buffer = new byte[0];
            return;
        }
        
        position = 0;
        count = bytes.Length;
        buffer = bytes;
    }

    public void Reset() {
        Array.Clear(buffer, 0, count);
        
        position = 0;
        count = 0;
    }

    public void Reset(byte[] bytes) {
        position = 0;
        if (bytes == null) {
            count = 0;
            buffer = new byte[0];
        }
        else {
            count = bytes.Length;
            buffer = bytes;
        }
    }
    
    public int AddBuffer(byte[] bytes){
        if (bytes == null) {
            throw new ArgumentNullException();
        }

        int total = count + bytes.Length;
        if (total > buffer.Length) {
            var temp = new byte[Math.Max(buffer.Length * 2, buffer.Length + bytes.Length)];
            Array.Copy(buffer, 0, temp, 0, count);
            Array.Copy(bytes, 0, temp, count, bytes.Length);
            buffer = temp;
        }
        else {
            Array.Copy(bytes, 0, buffer, count, bytes.Length);
        }

        return count = total;
    }

    public void Write(bool value) {
        CheckRange(1);
        buffer[Position] = value ? (byte) 1 : (byte) 0;
        Position += 1;
    }

    public bool ReadBool() {
        bool value = buffer[Position] == 1;
        Position += 1;
        return value;
    }

    public void Write(byte value) {
        CheckRange(1);
        buffer[Position] = value;
        Position += 1;
    }

    public byte ReadByte() {
        byte value = buffer[Position];
        Position += 1;
        return value;
    }

    public void Write(sbyte value) {
        CheckRange(1);
        buffer[Position] = (byte) value;
        Position += 1;
    }

    public sbyte ReadSByte() {
        sbyte value = (sbyte) buffer[Position];
        Position += 1;
        return value;
    }

    public void Write(char value) {
        CheckRange(2);

        for (int i = 0; i < 2; i++) {
            buffer[Position + i] = (byte) (value >> (8 * i));
        }
        
        Position += 2;
    }

    public char ReadChar() {
        char value = default(char);
        for (int i = 0; i < 2; i++) {
            value |= (char) (buffer[Position + i] << (8 * i));
        }
        Position += 2;
        return value;
    }

    public void Write(short value) {
        CheckRange(2);

        for (int i = 0; i < 2; i++) {
            buffer[Position + i] = (byte) (value >> (8 * i));
        }
        
        Position += 2;
    }

    public short ReadShort() {
        short value = default(short);
        for (int i = 0; i < 2; i++) {
            value |= (short) (buffer[Position + i] << (8 * i));
        }
        Position += 2;
        return value;
    }

    public void Write(ushort value) {
        CheckRange(2);

        for (int i = 0; i < 2; i++) {
            buffer[Position + i] = (byte) (value >> (8 * i));
        }

        Position += 2;
    }

    public ushort ReadUShort() {
        ushort value = default(ushort);
        for (int i = 0; i < 2; i++) {
            value |= (ushort) (buffer[Position + i] << (8 * i));
        }
        Position += 2;
        return value;
    }

    public void Write(int value) {
        CheckRange(4);
        
        for (int i = 0; i < 4; i++) {
            buffer[Position + i] = (byte) (value >> (8 * i));
        }

        Position += 4;
    }

    public int ReadInt() {
        int value = default(int);
        for (int i = 0; i < 4; i++) {
            value |= buffer[Position + i] << (8 * i);
        }
        Position += 4;
        return value;
    }

    public void Write(int[] value) {
        if (value == null) {
            value = new int[0];
        }

        int count = value.Length;
        Write(count);

        for (int i = 0; i < count; i++) {
            Write(value[i]);
        }
    }

    public int[] ReadIntArray() {
        int count = ReadInt();
        
        int[] res = new int[count];
        for (int i = 0; i < count; i++) {
            res[i] = ReadInt();
        }

        return res;
    }
    
    public void Write(uint value) {
        CheckRange(4);
        
        for (int i = 0; i < 4; i++) {
            buffer[Position + i] = (byte) (value >> (8 * i));
        }

        Position += 4;
    }

    public uint ReadUInt() {
        uint value = default(uint);
        for (int i = 0; i < 4; i++) {
            value |= (uint)buffer[Position + i] << (8 * i);
        }
        Position += 4;
        return value;
    }

    public void Write(long value) {
        CheckRange(8);
        
        for (int i = 0; i < 8; i++) {
            buffer[Position + i] = (byte) (value >> (8 * i));
        }

        Position += 8;
    }

    public long ReadLong() {
        long value = default(long);
        for (int i = 0; i < 8; i++) {
            value |= (long)buffer[Position + i] << (8 * i);
        }
        Position += 8;
        return value;
    }
    
    public void Write(ulong value) {
        CheckRange(8);
        
        for (int i = 0; i < 8; i++) {
            buffer[Position + i] = (byte) (value >> (8 * i));
        }

        Position += 8;
    }

    public ulong ReadULong() {
        ulong value = default(ulong);
        for (int i = 0; i < 8; i++) {
            value |= (ulong)buffer[Position + i] << (8 * i);
        }
        Position += 8;
        return value;
    }
    
    public unsafe void Write(float value) {
        Write(*(uint*) &value);
    }
    
    public unsafe float ReadFloat() {
        uint value = ReadUInt();
        return *(float*) &value;
    }

    public void Write(float[] value) {
        if (value == null) {
            value = new float[0];
        }

        int count = value.Length;
        Write(count);

        for (int i = 0; i < count; i++) {
            Write(value[i]);
        }
    }

    public float[] ReadFlaotArray() {
        int count = ReadInt();
        
        float[] res = new float[count];
        for (int i = 0; i < count; i++) {
            res[i] = ReadFloat();
        }

        return res;
    }

    public unsafe void Write(double value) {
        Write(*(ulong*) &value);
    }

    public unsafe double ReadDouble() {
        ulong value = ReadULong();
        return *(double*) &value;
    }

    public void Write(string value) {
        Write(value.Length);
        
        CheckRange(value.Length * 2);
        for (int i = 0; i < value.Length; i++) {
            buffer[Position + i * 2] = (byte) value[i];
            buffer[Position + i * 2 + 1] = (byte) (value[i] >> 8);
        }

        Position += value.Length * 2;
    }

    public string ReadString() {
        int count = ReadInt();
        StringBuilder builder = new StringBuilder(count);
        for (int i = 0; i < count; i++) {
            builder.Append(ReadChar());
        }

        return builder.ToString();
    }

    public void Write(string[] value) {
        if (value == null) {
            value = new string[0];
        }

        int count = value.Length;
        Write(count);
        for (int i = 0; i < count; i++) {
            Write(value[i]);
        }
    }

    public string[] ReadStringArray() {
        int count = ReadInt();
        string[] res = new string[count];
        for (int i = 0; i < count; i++) {
            res[i] = ReadString();
        }

        return res;
    }

    public void Write(Vector2 value) {
        Write(value.x);
        Write(value.y);
    }

    public Vector2 ReadVector2() {
        return new Vector2 {x = ReadFloat(), y = ReadFloat()};
    }

    public void Write(Vector3 value) {
        Write(value.x);
        Write(value.y);
        Write(value.z);
    }

    public Vector3 ReadVector3() {
        return new Vector3 {x = ReadFloat(), y = ReadFloat(), z = ReadFloat()};
    }

    public T ReadEnum<T>() {
        return (T)Enum.Parse(typeof(T), ReadString());
    }
    
    public bool CanRead() {
        return Position < count;
    }

    private void CheckRange(int size) {
        if (buffer.Length - Position >= size)
            return;
        
        byte[] temp = buffer;
        buffer = new byte[Math.Max(buffer.Length * 2, Position + size)];
        for (int i = 0; i < count; i++) {
            buffer[i] = temp[i];
        }
    }
}