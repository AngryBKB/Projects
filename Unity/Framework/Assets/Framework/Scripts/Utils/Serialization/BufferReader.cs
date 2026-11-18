using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace Framework.Serialization
{
    public struct BufferReader : IDisposable
    {
        public unsafe int position
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get { return handle->position; }
        }

        public unsafe int length
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get { return handle->length; }
        }

        public unsafe int capacity
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get { return handle->capacity; }
        }

        public unsafe Allocator allocator
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get { return handle->allocator; }
        }

        private unsafe BufferReaderHandle* handle;

        public unsafe bool isValid
        {
            get { return handle != null; }
        }

        private struct BufferReaderHandle
        {
            public unsafe byte* buffer;
            public int position;
            public int length;
            public int capacity;
            public Allocator allocator;
        }

        public unsafe BufferReader(int size, Allocator allocator = Allocator.Temp)
        {
            handle = CreateHandle(size, allocator);
        }

        public BufferReader(byte[] bytes) : this(bytes, bytes.Length)
        {
        }

        public unsafe BufferReader(byte[] bytes, int size, int offset = 0, Allocator allocator = Allocator.Temp)
        {
            CheckArgument(bytes, size, offset);
            handle = CreateHandle(size, allocator);
            CopyFrom(bytes, size, offset);
        }

        public unsafe BufferReader(byte* bytes, int length, int size, int offset = 0,
            Allocator allocator = Allocator.Temp)
        {
            CheckArgument(bytes, length, size, offset);
            handle = CreateHandle(size, allocator);
            CopyFrom(bytes, length, size, offset);
        }

        private static void CheckArgument(byte[] bytes, int size, int offset)
        {
            if (bytes == null)
            {
                throw new ArgumentNullException(nameof(bytes));
            }

            CheckArgument(bytes.Length, size, offset);
        }

        private static unsafe void CheckArgument(byte* bytes, int length, int size, int offset)
        {
            CheckArgument(length, size, offset);
            if (bytes == null && length > 0)
            {
                throw new ArgumentNullException(nameof(bytes));
            }
        }

        private static void CheckArgument(int length, int size, int offset)
        {
            if (length < 0)
            {
                throw new ArgumentException("Length cannot be negative");
            }

            if (size < 0)
            {
                throw new ArgumentException("Size cannot be negative");
            }

            if (offset < 0)
            {
                throw new ArgumentException("Offset cannot be negative");
            }

            if (length - offset < size)
            {
                throw new ArgumentException("Size and offset cannot be larger than the length of the bytes array");
            }
        }

        public unsafe void CopyFrom(byte[] bytes, int size, int offset, int desOffset = 0)
        {
            CheckArgument(bytes, size, offset);
            fixed (byte* ptr = bytes)
            {
                CopyFrom(ptr, bytes.Length, size, offset, desOffset);
            }
        }

        public unsafe void CopyFrom(byte* bytes, int byteLength, int size, int offset, int desOffset = 0)
        {
            CheckArgument(bytes, byteLength, size, offset);
            if (desOffset < 0 || desOffset > handle->capacity)
            {
                throw new Exception($"CopyFrom desOffset {desOffset} is out of range [0, {handle->capacity}]");
            }

            if (size > handle->capacity - desOffset)
            {
                throw new Exception($"CopyFrom size {size} desOffset {desOffset} is larger than buffer size {handle->capacity}");
            }

            if (size > 0)
            {
                UnsafeUtility.MemCpy(handle->buffer + desOffset, bytes + offset, size);
            }

            handle->length = desOffset + size;
            Seek(0);
        }

        private static unsafe BufferReaderHandle* CreateHandle(int size, Allocator allocator = Allocator.Temp)
        {
            var readerHandle = (BufferReaderHandle*)UnsafeUtility.Malloc(sizeof(BufferReaderHandle), UnsafeUtility.AlignOf<BufferReaderHandle>(), allocator);
            readerHandle->buffer = (byte*)UnsafeUtility.Malloc(size, UnsafeUtility.AlignOf<byte>(), allocator);
            readerHandle->length = size;
            readerHandle->capacity = size;
            readerHandle->position = 0;
            readerHandle->allocator = allocator;
            return readerHandle;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public unsafe void Seek(int pos)
        {
            if (pos < 0)
            {
                throw new ArgumentException("Position cannot be negative");
            }

            handle->position = Math.Min(pos, handle->length);
        }

        private unsafe void ReadBytes(byte* bytes, int size, int offset = 0)
        {
            CheckRange(size);
            UnsafeUtility.MemCpy(bytes + offset, handle->buffer + handle->position, size);
            handle->position += size;
        }

        public unsafe void Read(out byte value)
        {
            CheckRange(1);
            value = handle->buffer[handle->position];
            handle->position += 1;
        }

        public unsafe void Read<T>(out T value) where T : unmanaged
        {
            fixed (T* ptr = &value)
            {
                ReadBytes((byte*)ptr, sizeof(T));
            }
        }

        public unsafe void Read<T>(out ArraySegment<T> value) where T : unmanaged
        {
            Read(out T[] array);
            value = new ArraySegment<T>(array);
        }

        public unsafe void Read<T>(out NativeArray<T> value, Allocator arrayAllocator) where T : unmanaged
        {
            Read(out int count);
            CheckLength(count, sizeof(T));
            value = new NativeArray<T>(count, arrayAllocator);
            var ptr = (byte*)value.GetUnsafePtr();
            ReadBytes(ptr, sizeof(T) * count);
        }

        public unsafe void Read<T>(out T[] value) where T : unmanaged
        {
            Read(out int count);
            CheckLength(count, sizeof(T));
            value = new T[count];
            fixed (T* ptr = value)
            {
                ReadBytes((byte*)ptr, sizeof(T) * count);
            }
        }

        public unsafe void Read(out byte[] value)
        {
            Read(out int count);
            CheckLength(count, 1);
            value = new byte[count];
            fixed (byte* ptr = value)
            {
                ReadBytes(ptr, count);
            }
        }

        public unsafe void Read(out string value)
        {
            Read(out int count);
            CheckLength(count, 2);

            if (count == 0)
            {
                value = string.Empty;
                return;
            }

            var chars = new char[count];
            fixed (char* ptr = chars)
            {
                ReadBytes((byte*)ptr, 2 * count);
            }

            value = new string(chars);
        }

        public unsafe byte* GetUnsafePtr()
        {
            return handle->buffer;
        }

        public unsafe byte* GetUnsafePtrAtCurrentPosition()
        {
            return handle->buffer + handle->position;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private unsafe void CheckRange(int size)
        {
            if (handle->position > handle->length - size)
            {
                throw new OverflowException("Reading past the end of the buffer");
            }
        }

        private unsafe void CheckLength(int readLength, int elementSize)
        {
            if (readLength < 0 || readLength > (handle->length - handle->position) / elementSize)
            {
                throw new InvalidOperationException($"Invalid read length: length={readLength}, elementSize={elementSize}, readable={handle->length - handle->position}");
            }
        }

        public unsafe byte[] ToArray()
        {
            var bytes = new byte[handle->length];
            fixed (byte* ptr = bytes)
            {
                UnsafeUtility.MemCpy(ptr, handle->buffer, handle->length);
            }

            return bytes;
        }

        public unsafe void Dispose()
        {
            if (handle != null)
            {
                if (handle->buffer != null)
                {
                    UnsafeUtility.Free(handle->buffer, handle->allocator);
                    handle->buffer = null;
                }

                UnsafeUtility.Free(handle, handle->allocator);
                handle = null;
            }
        }
    }
}