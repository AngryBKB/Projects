using System;
using System.Text;
using UnityEngine;

namespace Framework.Core
{
    public class BinaryBuffer
    {
        private int m_Position;
        public byte[] buffer { get; private set; }

        public int count { get; private set; }

        public int position
        {
            get
            {
                return m_Position;
            }
            set
            {
                CheckRange(value - m_Position);
                m_Position = value;
                if (m_Position > count)
                {
                    count = m_Position;
                }
            }
        }

        public BinaryBuffer(int capacity = 128)
        {
            count = 0;
            m_Position = 0;
            buffer = new byte[capacity];
        }

        public BinaryBuffer(byte[] bytes) : this(bytes, bytes.Length)
        {
        }

        public BinaryBuffer(byte[] bytes, int length)
        {
            if (bytes == null)
            {
                buffer = new byte[0];
                return;
            }

            m_Position = 0;
            count = length;
            buffer = new byte[count];
            Array.Copy(bytes, 0, buffer, 0, count);
        }

        public void Xor(byte key)
        {
            for (int i = 0; i < count; i++)
            {
                buffer[i] ^= key;
            }
        }

        public void Write(bool value)
        {
            CheckRange(1);
            buffer[position] = value ? (byte) 1 : (byte) 0;
            position += 1;
        }

        public bool ReadBool()
        {
            var value = buffer[position] == 1;
            position += 1;
            return value;
        }

        public void Write(byte value)
        {
            CheckRange(1);
            buffer[position] = value;
            position += 1;
        }

        public byte ReadByte()
        {
            var value = buffer[position];
            position += 1;
            return value;
        }

        public void Write(sbyte value)
        {
            CheckRange(1);
            buffer[position] = (byte) value;
            position += 1;
        }

        public sbyte ReadSByte()
        {
            var value = (sbyte) buffer[position];
            position += 1;
            return value;
        }

        public void Write(char value)
        {
            CheckRange(2);

            for (int i = 0; i < 2; i++)
            {
                buffer[position + i] = (byte) (value >> (8 * i));
            }

            position += 2;
        }

        public char ReadChar()
        {
            var value = (char) buffer[position];
            value |= (char) (buffer[position + 1] << 8);

            position += 2;
            return value;
        }

        public void Write(short value)
        {
            CheckRange(2);

            buffer[position] = (byte) (value);
            buffer[position + 1] = (byte) (value >> 8);

            position += 2;
        }

        public short ReadShort()
        {
            var value = (short) buffer[position];
            value |= (short) (buffer[position + 1] << (8 * 1));

            position += 2;
            return value;
        }

        public void Write(ushort value)
        {
            CheckRange(2);

            buffer[position] = (byte) value;
            buffer[position + 1] = (byte) (value >> 8);

            position += 2;
        }

        public ushort ReadUShort()
        {
            var value = (ushort) buffer[position];
            value |= (ushort) (buffer[position + 1] << 8);

            position += 2;
            return value;
        }

        public void Write(int value)
        {
            CheckRange(4);

            for (var i = 0; i < 4; i++)
            {
                buffer[position + i] = (byte) (value >> (8 * i));
            }

            position += 4;
        }

        public int ReadInt()
        {
            var value = default(int);
            for (var i = 0; i < 4; i++)
            {
                value |= buffer[position + i] << (8 * i);
            }

            position += 4;
            return value;
        }

        public void Write(uint value)
        {
            CheckRange(4);

            for (var i = 0; i < 4; i++)
            {
                buffer[position + i] = (byte) (value >> (8 * i));
            }

            position += 4;
        }

        public uint ReadUInt()
        {
            var value = default(uint);
            for (var i = 0; i < 4; i++)
            {
                value |= (uint) buffer[position + i] << (8 * i);
            }

            position += 4;
            return value;
        }

        public void Write(long value)
        {
            CheckRange(8);

            for (var i = 0; i < 8; i++)
            {
                buffer[position + i] = (byte) (value >> (8 * i));
            }

            position += 8;
        }

        public long ReadLong()
        {
            var value = default(long);
            for (var i = 0; i < 8; i++)
            {
                value |= (long) buffer[position + i] << (8 * i);
            }

            position += 8;
            return value;
        }

        public void Write(ulong value)
        {
            CheckRange(8);

            for (var i = 0; i < 8; i++)
            {
                buffer[position + i] = (byte) (value >> (8 * i));
            }

            position += 8;
        }

        public ulong ReadULong()
        {
            var value = default(ulong);
            for (var i = 0; i < 8; i++)
            {
                value |= (ulong) buffer[position + i] << (8 * i);
            }

            position += 8;
            return value;
        }

        public unsafe void Write(float value)
        {
            Write(*(uint*) &value);
        }

        public unsafe float ReadFloat()
        {
            var value = ReadUInt();
            return *(float*) &value;
        }

        public unsafe void Write(double value)
        {
            Write(*(ulong*) &value);
        }

        public unsafe double ReadDouble()
        {
            var value = ReadULong();
            return *(double*) &value;
        }

        public void Write(string value)
        {
            var length = string.IsNullOrEmpty(value) ? 0 : value.Length;
            Write(length);

            CheckRange(length * 2);
            for (var i = 0; i < length; i++)
            {
                buffer[position + i * 2] = (byte) value[i];
                buffer[position + i * 2 + 1] = (byte) (value[i] >> 8);
            }

            position += length * 2;
        }

        public string ReadString()
        {
            var length = ReadInt();
            var builder = new StringBuilder(length);
            for (var i = 0; i < length; i++)
            {
                var value = (char) buffer[position + i * 2];
                value |= (char) (buffer[position + i * 2 + 1] << 8);

                builder.Append(value);
            }

            position += 2 * length;
            return builder.ToString();
        }

        public void Write(Vector2 value)
        {
            Write(value.x);
            Write(value.y);
        }

        public Vector2 ReadVector2()
        {
            return new Vector2 {x = ReadFloat(), y = ReadFloat()};
        }

        public void Write(Vector3 value)
        {
            Write(value.x);
            Write(value.y);
            Write(value.z);
        }

        public Vector3 ReadVector3()
        {
            return new Vector3 {x = ReadFloat(), y = ReadFloat(), z = ReadFloat()};
        }

        public bool CanRead()
        {
            return position < count;
        }

        public void Clear()
        {
            Array.Clear(buffer, 0, buffer.Length);
        }

        private void CheckRange(int size)
        {
            if (buffer.Length - position >= size)
            {
                return;
            }

            var temp = buffer;
            buffer = new byte[Math.Max(buffer.Length * 2, position + size)];
            Array.Copy(temp, 0, buffer, 0, count);
        }
    }   

}