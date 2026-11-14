using System;

namespace Framework.Buffers
{
    public class BinaryBuffer : IDisposable
    {
        private byte[] buffer;
        private int count;
        private int position;

        public BinaryBuffer(int capacity = 128)
        {
            count = 0;
            position = 0;
            buffer = new byte[capacity];
        }

        public BinaryBuffer(byte[] bytes) : this(bytes, bytes.Length)
        {
        }

        public BinaryBuffer(byte[] bytes, int length)
        {
            if (length < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(length), length, "Length must be non-negative.");
            }
            
            if (bytes == null)
            {
                buffer = Array.Empty<byte>();
                return;
            }

            position = 0;
            count = length;
            buffer = new byte[count];
            Buffer.BlockCopy(bytes, 0, buffer, 0, count);
        }
        
        public ArraySegment<byte> GetBuffer()
        {
            return new ArraySegment<byte>(buffer, 0, count);
        }
        
        public int GetCount()
        {
            return count;
        }

        public int GetPosition()
        {
            return position;
        }

        public void SetPosition(int newPosition)
        {
            if (newPosition < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(newPosition), newPosition, "Position must be non-negative.");
            }
            
            CheckRange(newPosition - position);
            position = newPosition;
            if (position > count)
            {
                count = position;
            }
        }
        
        public bool CanRead()
        {
            return position < count;
        }

        public void Xor(byte key)
        {
            for (var i = 0; i < count; i++)
            {
                buffer[i] ^= key;
            }
        }

        public void CopyFrom(byte[] bytes)
        {
            position = 0;
            if (bytes == null)
            {
                count = 0;
                return;
            }

            count = bytes.Length;
            if (buffer.Length < count)
            {
                buffer = new byte[count];
            }

            Buffer.BlockCopy(bytes, 0, buffer, 0, count);
        }

        public void Clear()
        {
            count = 0;
            position = 0;
            Array.Clear(buffer, 0, buffer.Length);
        }

        #region bool

        public void Write(bool value)
        {
            CheckRange(1);
            buffer[position] = value ? (byte) 1 : (byte) 0;
            position += 1;
            if (position > count)
            {
                count = position;
            }
        }

        public void Write(bool[] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Write(bool[][] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }
        
        public void Write(bool[][][] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Read(out bool value)
        {
            CheckReadRange(1);
            value = buffer[position] == 1;
            position += 1;
        }

        public void Read(out bool[] value)
        {
            Read(out int length);
            CheckReadRange(length);
            value = new bool[length];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        public void Read(out bool[][] value)
        {
            Read(out int length);
            CheckReadRange(length);
            value = new bool[length][];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }
        
        public void Read(out bool[][][] value)
        {
            Read(out int length);
            CheckReadRange(length);
            value = new bool[length][][];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        #endregion

        #region byte

        public void Write(byte value)
        {
            CheckRange(1);
            buffer[position] = value;
            position += 1;
            if (position > count)
            {
                count = position;
            }
        }
        
        public void Write(byte[] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }
        
        public void Write(byte[][] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }
        
        public void Write(byte[][][] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Read(out byte value)
        {
            CheckReadRange(1);
            value = buffer[position];
            position += 1;
        }
        
        public void Read(out byte[] value)
        {
            Read(out int length);
            CheckReadRange(length);
            value = new byte[length];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        public void Read(out byte[][] value)
        {
            Read(out int length);
            CheckReadLength(length, 4);
            value = new byte[length][];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        public void Read(out byte[][][] value)
        {
            Read(out int length);
            CheckReadLength(length, 4);
            value = new byte[length][][];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        #endregion

        #region sbyte

        public void Write(sbyte value)
        {
            CheckRange(1);
            buffer[position] = (byte) value;
            position += 1;
            if (position > count)
            {
                count = position;
            }
        }
        
        public void Write(sbyte[] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Write(sbyte[][] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Write(sbyte[][][] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Read(out sbyte value)
        {
            CheckReadRange(1);
            value = (sbyte) buffer[position];
            position += 1;
        }
        
        public void Read(out sbyte[] value)
        {
            Read(out int length);
            CheckReadRange(length);
            value = new sbyte[length];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        public void Read(out sbyte[][] value)
        {
            Read(out int length);
            CheckReadLength(length, 4);
            value = new sbyte[length][];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        public void Read(out sbyte[][][] value)
        {
            Read(out int length);
            CheckReadLength(length, 4);
            value = new sbyte[length][][];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        #endregion

        #region char

        public void Write(char value)
        {
            CheckRange(2);
            for (int i = 0; i < 2; i++)
            {
                buffer[position + i] = (byte) (value >> (8 * i));
            }

            position += 2;
            if (position > count)
            {
                count = position;
            }
        }
        
        public void Write(char[] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Write(char[][] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Write(char[][][] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Read(out char value)
        {
            CheckReadRange(2);
            value = (char) buffer[position];
            value |= (char) (buffer[position + 1] << 8);

            position += 2;
        }
        
        public void Read(out char[] value)
        {
            Read(out int length);
            CheckReadLength(length, 2);
            value = new char[length];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        public void Read(out char[][] value)
        {
            Read(out int length);
            CheckReadLength(length, 4);
            value = new char[length][];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        public void Read(out char[][][] value)
        {
            Read(out int length);
            CheckReadLength(length, 4);
            value = new char[length][][];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        #endregion

        #region short

        public void Write(short value)
        {
            CheckRange(2);
            for (int i = 0; i < 2; i++)
            {
                buffer[position + i] = (byte) (value >> (8 * i));
            }

            position += 2;
            if (position > count)
            {
                count = position;
            }
        }
        
        public void Write(short[] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Write(short[][] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Write(short[][][] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Read(out short value)
        {
            CheckReadRange(2);
            value = default;
            for (int i = 0; i < 2; i++)
            {
                value |= (short) (buffer[position + i] << (8 * i));
            }

            position += 2;
        }
        
        public void Read(out short[] value)
        {
            Read(out int length);
            CheckReadLength(length, 2);
            value = new short[length];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        public void Read(out short[][] value)
        {
            Read(out int length);
            CheckReadLength(length, 4);
            value = new short[length][];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        public void Read(out short[][][] value)
        {
            Read(out int length);
            CheckReadLength(length, 4);
            value = new short[length][][];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        #endregion

        #region ushort

        public void Write(ushort value)
        {
            CheckRange(2);
            for (var i = 0; i < 2; i++)
            {
                buffer[position + i] = (byte) (value >> (8 * i));
            }

            position += 2;
            if (position > count)
            {
                count = position;
            }
        }

        public void Write(ushort[] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Write(ushort[][] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Write(ushort[][][] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }
        
        public void Read(out ushort value)
        {
            CheckReadRange(2);
            value = default;
            for (int i = 0; i < 2; i++)
            {
                value |= (ushort) (buffer[position + i] << (8 * i));
            }

            position += 2;
        }
        
        public void Read(out ushort[] value)
        {
            Read(out int length);
            CheckReadLength(length, 2);
            value = new ushort[length];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        public void Read(out ushort[][] value)
        {
            Read(out int length);
            CheckReadLength(length, 4);
            value = new ushort[length][];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        public void Read(out ushort[][][] value)
        {
            Read(out int length);
            CheckReadLength(length, 4);
            value = new ushort[length][][];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        #endregion

        #region int

        public void Write(int value)
        {
            CheckRange(4);
            for (var i = 0; i < 4; i++)
            {
                buffer[position + i] = (byte) (value >> (8 * i));
            }

            position += 4;
            if (position > count)
            {
                count = position;
            }
        }
        
        public void Write(int[] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Write(int[][] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Write(int[][][] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Read(out int value)
        {
            CheckReadRange(4);
            value = default;
            for (var i = 0; i < 4; i++)
            {
                value |= buffer[position + i] << (8 * i);
            }

            position += 4;
        }
        
        public void Read(out int[] value)
        {
            Read(out int length);
            CheckReadLength(length, 4);
            value = new int[length];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        public void Read(out int[][] value)
        {
            Read(out int length);
            CheckReadLength(length, 4);
            value = new int[length][];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        public void Read(out int[][][] value)
        {
            Read(out int length);
            CheckReadLength(length, 4);
            value = new int[length][][];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        #endregion

        #region uint

        public void Write(uint value)
        {
            CheckRange(4);
            for (var i = 0; i < 4; i++)
            {
                buffer[position + i] = (byte) (value >> (8 * i));
            }

            position += 4;
            if (position > count)
            {
                count = position;
            }
        }
        
        public void Write(uint[] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Write(uint[][] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Write(uint[][][] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Read(out uint value)
        {
            CheckReadRange(4);
            value = default;
            for (var i = 0; i < 4; i++)
            {
                value |= (uint) buffer[position + i] << (8 * i);
            }

            position += 4;
        }
        
        public void Read(out uint[] value)
        {
            Read(out int length);
            CheckReadLength(length, 4);
            value = new uint[length];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        public void Read(out uint[][] value)
        {
            Read(out int length);
            CheckReadLength(length, 4);
            value = new uint[length][];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        public void Read(out uint[][][] value)
        {
            Read(out int length);
            CheckReadLength(length, 4);
            value = new uint[length][][];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        #endregion

        #region long

        public void Write(long value)
        {
            CheckRange(8);
            for (var i = 0; i < 8; i++)
            {
                buffer[position + i] = (byte) (value >> (8 * i));
            }

            position += 8;
            if (position > count)
            {
                count = position;
            }
        }
        
        public void Write(long[] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Write(long[][] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Write(long[][][] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Read(out long value)
        {
            CheckReadRange(8);
            value = default;
            for (var i = 0; i < 8; i++)
            {
                value |= (long) buffer[position + i] << (8 * i);
            }

            position += 8;
        }
        
        public void Read(out long[] value)
        {
            Read(out int length);
            CheckReadLength(length, 8);
            value = new long[length];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        public void Read(out long[][] value)
        {
            Read(out int length);
            CheckReadLength(length, 4);
            value = new long[length][];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        public void Read(out long[][][] value)
        {
            Read(out int length);
            CheckReadLength(length, 4);
            value = new long[length][][];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        #endregion

        #region ulong

        public void Write(ulong value)
        {
            CheckRange(8);
            for (var i = 0; i < 8; i++)
            {
                buffer[position + i] = (byte) (value >> (8 * i));
            }

            position += 8;
            if (position > count)
            {
                count = position;
            }
        }
        
        public void Write(ulong[] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Write(ulong[][] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Write(ulong[][][] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Read(out ulong value)
        {
            CheckReadRange(8);
            value = default;
            for (var i = 0; i < 8; i++)
            {
                value |= (ulong) buffer[position + i] << (8 * i);
            }

            position += 8;
        }
        
        public void Read(out ulong[] value)
        {
            Read(out int length);
            CheckReadLength(length, 8);
            value = new ulong[length];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        public void Read(out ulong[][] value)
        {
            Read(out int length);
            CheckReadLength(length, 4);
            value = new ulong[length][];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        public void Read(out ulong[][][] value)
        {
            Read(out int length);
            CheckReadLength(length, 4);
            value = new ulong[length][][];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        #endregion

        #region float

        public unsafe void Write(float value)
        {
            Write(*(uint*) &value);
        }
        
        public void Write(float[] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Write(float[][] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Write(float[][][] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public unsafe void Read(out float value)
        {
            Read(out uint temp);
            value = *(float*) &temp;
        }
        
        public void Read(out float[] value)
        {
            Read(out int length);
            CheckReadLength(length, 4);
            value = new float[length];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        public void Read(out float[][] value)
        {
            Read(out int length);
            CheckReadLength(length, 4);
            value = new float[length][];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        public void Read(out float[][][] value)
        {
            Read(out int length);
            CheckReadLength(length, 4);
            value = new float[length][][];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        #endregion

        #region double

        public unsafe void Write(double value)
        {
            Write(*(ulong*) &value);
        }
        
        public void Write(double[] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Write(double[][] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Write(double[][][] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public unsafe void Read(out double value)
        {
            Read(out ulong temp);
            value = *(double*) &temp;
        }
        
        public void Read(out double[] value)
        {
            Read(out int length);
            CheckReadLength(length, 8);
            value = new double[length];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        public void Read(out double[][] value)
        {
            Read(out int length);
            CheckReadLength(length, 4);
            value = new double[length][];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        public void Read(out double[][][] value)
        {
            Read(out int length);
            CheckReadLength(length, 4);
            value = new double[length][][];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        #endregion

        #region string

        public void Write(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                CheckRange(length * 2);
                for (var i = 0; i < length; i++)
                {
                    buffer[position + i * 2] = (byte) value[i];
                    buffer[position + i * 2 + 1] = (byte) (value[i] >> 8);
                }

                position += length * 2;
                if (position > count)
                {
                    count = position;
                }
            }
        }
        
        public void Write(string[] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Write(string[][] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Write(string[][][] value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var length = value.Length;
                Write(length);

                for (var i = 0; i < length; i++)
                {
                    Write(value[i]);
                }
            }
        }

        public void Read(out string value)
        {
            Read(out int length);
            CheckReadLength(length, 2);
            value = string.Create(length, 0, (span, _) =>
            {
                for (var i = 0; i < length; i++)
                {
                    var temp = (char) buffer[position + i * 2];
                    temp |= (char) (buffer[position + i * 2 + 1] << 8);
                    span[i] = temp;
                }
            });
            
            position += 2 * length;
        }
        
        public void Read(out string[] value)
        {
            Read(out int length);
            CheckReadLength(length, 4);
            value = new string[length];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        public void Read(out string[][] value)
        {
            Read(out int length);
            CheckReadLength(length, 4);
            value = new string[length][];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        public void Read(out string[][][] value)
        {
            Read(out int length);
            CheckReadLength(length, 4);
            value = new string[length][][];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        #endregion

        public void CheckReadRange(int size)
        {
            if (size < 0 || size > count - position)
            {
                throw new InvalidOperationException($"Read out of range: position={position}, count={count}, size={size}");
            }
        }
        
        public void CheckReadLength(int length, int elementSize)
        {
            if (length < 0 || length > (count - position) / elementSize)
            {
                throw new InvalidOperationException($"Invalid read length: length={length}, readable={count - position}");
            }
        }
        
        private void CheckRange(int size)
        {
            if (buffer.Length - position >= size)
            {
                return;
            }

            var temp = buffer;
            buffer = new byte[Math.Max(buffer.Length * 2, position + size)];
            Buffer.BlockCopy(temp, 0, buffer, 0, count);
        }

        public virtual void Dispose()
        {
            Clear();
        }
    }
}