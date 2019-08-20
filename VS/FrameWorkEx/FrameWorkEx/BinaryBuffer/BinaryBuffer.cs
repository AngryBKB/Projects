using System;
using System.Text;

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

    public BinaryBuffer(byte[] bytes) : this(bytes, bytes.Length) {
        
    }

    public BinaryBuffer(byte[] bytes, int length) {
        if (bytes == null) {
            buffer = new byte[0];
            return;
        }
        
        position = 0;
        count = length;
        buffer = new byte[count];
        Array.Copy(bytes, 0, buffer, 0, count);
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

    public bool CanRead() {
        return Position < count;
    }

    public void Clear() {
        Array.Clear(buffer, 0, count);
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