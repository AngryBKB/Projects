using System;
using System.Runtime.InteropServices;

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
                if (length > 0)
                {
                    throw new ArgumentNullException(nameof(bytes), "bytes is null but length is greater than zero.");
                }

                buffer = Array.Empty<byte>();
                return;
            }

            if (length > bytes.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(length), length, $"Length is greater than the source array size {bytes.Length}.");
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
            SetPositionInternal(newPosition);
        }

        private void SetPositionInternal(int newPosition)
        {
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

        public unsafe void Write<T>(T value) where T : unmanaged
        {
            var size = sizeof(T);
            CheckRange(size);
            MemoryMarshal.Write(buffer.AsSpan(position, size), ref value);
            SetPositionInternal(position + size);
        }

        public unsafe T Read<T>() where T : unmanaged
        {
            var size = sizeof(T);
            CheckReadRange(size);
            var value = MemoryMarshal.Read<T>(buffer.AsSpan(position, size));

            position += size;
            return value;
        }

        public void Read<T>(out T value) where T : unmanaged
        {
            value = Read<T>();
        }

        #region bool

        public void Write(bool value)
        {
            CheckRange(1);
            buffer[position] = value ? (byte) 1 : (byte) 0;
            SetPositionInternal(position + 1);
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
            Write<byte>(value);
        }

        public void Read(out byte value)
        {
            value = Read<byte>();
        }

        #endregion

        #region sbyte

        public void Write(sbyte value)
        {
            Write<sbyte>(value);
        }

        public void Read(out sbyte value)
        {
            value = Read<sbyte>();
        }

        #endregion

        #region char

        public void Write(char value)
        {
            Write<char>(value);
        }

        public void Read(out char value)
        {
            value = Read<char>();
        }

        #endregion

        #region short

        public void Write(short value)
        {
            Write<short>(value);
        }

        public void Read(out short value)
        {
            value = Read<short>();
        }

        #endregion

        #region ushort

        public void Write(ushort value)
        {
            Write<ushort>(value);
        }

        public void Read(out ushort value)
        {
            value = Read<ushort>();
        }

        #endregion

        #region int

        public void Write(int value)
        {
            Write<int>(value);
        }

        public void Read(out int value)
        {
            value = Read<int>();
        }

        #endregion

        #region uint

        public void Write(uint value)
        {
            Write<uint>(value);
        }

        public void Read(out uint value)
        {
            value = Read<uint>();
        }

        #endregion

        #region long

        public void Write(long value)
        {
            Write<long>(value);
        }

        public void Read(out long value)
        {
            value = Read<long>();
        }

        #endregion

        #region ulong

        public void Write(ulong value)
        {
            Write<ulong>(value);
        }

        public void Read(out ulong value)
        {
            value = Read<ulong>();
        }

        #endregion

        #region float

        public void Write(float value)
        {
            Write<float>(value);
        }

        public void Read(out float value)
        {
            value = Read<float>();
        }

        #endregion

        #region double

        public void Write(double value)
        {
            Write<double>(value);
        }

        public void Read(out double value)
        {
            value = Read<double>();
        }

        #endregion

        #region array

        public void Write<T>(T[] value) where T : unmanaged
        {
            if (value == null)
            {
                Write(0);
                return;
            }

            var length = value.Length;
            Write(length);

            var bytes = MemoryMarshal.AsBytes(value.AsSpan());
            var byteCount = bytes.Length;
            CheckRange(byteCount);
            bytes.CopyTo(buffer.AsSpan(position, byteCount));
            SetPositionInternal(position + byteCount);
        }

        public void Write<T>(T[][] value) where T : unmanaged
        {
            if (value == null)
            {
                Write(0);
                return;
            }

            var length = value.Length;
            Write(length);

            for (var i = 0; i < length; i++)
            {
                Write(value[i]);
            }
        }

        public void Write<T>(T[][][] value) where T : unmanaged
        {
            if (value == null)
            {
                Write(0);
                return;
            }

            var length = value.Length;
            Write(length);

            for (var i = 0; i < length; i++)
            {
                Write(value[i]);
            }
        }

        public unsafe void Read<T>(out T[] value) where T : unmanaged
        {
            Read(out int length);
            var byteCount = checked(length * sizeof(T));
            CheckReadRange(byteCount);
            value = new T[length];
            buffer.AsSpan(position, byteCount).CopyTo(MemoryMarshal.AsBytes(value.AsSpan()));
            position += byteCount;
        }

        public void Read<T>(out T[][] value) where T : unmanaged
        {
            Read(out int length);
            CheckReadLength(length, 4);
            value = new T[length][];
            for (var i = 0; i < length; i++)
            {
                Read(out value[i]);
            }
        }

        public void Read<T>(out T[][][] value) where T : unmanaged
        {
            Read(out int length);
            CheckReadLength(length, 4);
            value = new T[length][][];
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

                var byteCount = length * 2;
                CheckRange(byteCount);
                MemoryMarshal.AsBytes(value.AsSpan()).CopyTo(buffer.AsSpan(position, byteCount));
                SetPositionInternal(position + byteCount);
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
            value = MemoryMarshal.Cast<byte, char>(buffer.AsSpan(position, length * 2)).ToString();
            position += length * 2;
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
