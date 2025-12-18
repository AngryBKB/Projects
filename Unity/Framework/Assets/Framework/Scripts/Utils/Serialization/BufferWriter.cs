using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace Framework.Serialization
{
    public struct BufferWriter : IDisposable
    {
        private unsafe BufferWriterHandle* handle;

        public unsafe int position
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                return handle->position;
            }
        }
        
        public unsafe int length
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                return handle->length;
            }
        }
        
        public unsafe int capacity
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                return handle->capacity;
            }
        }
        
        public unsafe Allocator allocator
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                return handle->allocator;
            }
        }

        public unsafe bool isValid
        {
            get
            {
                return handle != null;
            }
        }

        private struct BufferWriterHandle
        {
            public unsafe byte* buffer;
            public int position;
            public int length;
            public int capacity;
            public Allocator allocator;
        }

        public unsafe BufferWriter(int size, Allocator allocator = Allocator.Temp)
        {
            handle = (BufferWriterHandle*)UnsafeUtility.Malloc(sizeof(BufferWriterHandle), UnsafeUtility.AlignOf<BufferWriterHandle>(), allocator);
            handle->capacity = size;
            handle->allocator = allocator;

            if (size > 0)
            {
                handle->buffer = (byte*)UnsafeUtility.Malloc(size, UnsafeUtility.AlignOf<byte>(), allocator);
            }
            else
            {
                handle->buffer = null;
            }
            
            handle->position = 0;
            handle->length = 0;
        }

        public static BufferWriter Create()
        {
            return new BufferWriter(1024);
        }

        public unsafe void Seek(int pos)
        {
            handle->position = Math.Min(pos, handle->capacity);
            if (handle->position > handle->length)
            {
                handle->length = handle->position;
            }
        }

        public unsafe void Truncate(int pos = -1)
        {
            if (pos < 0)
            {
                pos = handle->position;
            }
            else
            {
                pos = Math.Min(pos, handle->capacity);
            }

            if (handle->position > pos)
            {
                handle->position = pos;
            }

            if (handle->length > pos)
            {
                handle->length = pos;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private unsafe void AddPosition(int add)
        {
            handle->position += add;
            if (handle->position > handle->length)
            {
                handle->length = handle->position;
            }
        }
        
        internal unsafe void WriteBytes(byte* bytes, int size, int offset = 0)
        {
            CheckRange(size);
            UnsafeUtility.MemCpy(handle->buffer + handle->position, bytes + offset, size);
            AddPosition(size);
        }

        public unsafe void Write(byte value)
        {
            CheckRange(1);
            handle->buffer[handle->position] = value;
            AddPosition(1);
        }
        
        public unsafe void Write<T>(in T value) where T : unmanaged
        {
            fixed (T* ptr = &value)
            {
                WriteBytes((byte*)ptr, sizeof(T));
            }
        }

        public unsafe void Write<T>(T[] value) where T : unmanaged
        {
            var count = value.Length;
            Write(count);
            fixed (T* ptr = value)
            {
                WriteBytes((byte*)ptr, sizeof(T) * count);
            }
        }

        public unsafe void Write<T>(T[] value, int size, int offset) where T : unmanaged
        {
            Write(size);
            fixed (T* ptr = value)
            {
                WriteBytes((byte*)ptr, sizeof(T) * size, sizeof(T) * offset);
            }
        }

        public unsafe void Write<T>(ArraySegment<T> value) where T : unmanaged
        {
            var count = value.Count;
            Write(count);
            fixed (T* ptr = value.Array)
            {
                WriteBytes((byte*)ptr, sizeof(T) * count, sizeof(T) * value.Offset);
            }
        }

        public unsafe void Write<T>(NativeArray<T> value) where T : unmanaged
        {
            var count = value.Length;
            Write(count);
            var ptr = (byte*)value.GetUnsafePtr();
            WriteBytes(ptr, sizeof(T) * count);
        }

        public unsafe void Write<T>(NativeArray<T> value, int size, int offset) where T : unmanaged
        {
            Write(size);
            var ptr = (byte*)value.GetUnsafePtr();
            WriteBytes(ptr, sizeof(T) * size, sizeof(T) * offset);
        }
        
        public unsafe void Write(string value)
        {
            var count = value.Length;
            Write(count);
            fixed (char* ptr = value)
            {
                WriteBytes((byte*)ptr, sizeof(char) * count);
            }
        }
        
        public unsafe void Write(byte[] value)
        {
            var count = value.Length;
            Write(count);
            fixed (byte* ptr = value)
            {
                WriteBytes(ptr, sizeof(byte) * count);
            }
        }
        
        public unsafe void Write(byte[] value, int size, int offset)
        {
            Write(size);
            fixed (byte* ptr = value)
            {
                WriteBytes(ptr, sizeof(byte)* size, sizeof(byte) * offset);
            }
        }

        public static unsafe int GetWriteSize<T>() where T : unmanaged
        {
            return sizeof(T);
        }

        public static unsafe int GetWriteSize<T>(T[] value) where T : unmanaged
        {
            return sizeof(T) * value.Length;
        }

        public static unsafe int GetWriteSize(string value)
        {
            return sizeof(int) + value.Length * sizeof(char);
        }
        
        private unsafe void CheckRange(int size)
        {
            if (handle->capacity - handle->position >= size)
            {
                return;
            }

            var newSize = Math.Max(handle->capacity * 2, handle->position + size);
            var temp = (byte*)UnsafeUtility.Malloc(newSize, UnsafeUtility.AlignOf<byte>(), handle->allocator);

            if (handle->buffer != null)
            {
                UnsafeUtility.MemCpy(temp, handle->buffer, handle->length);
                UnsafeUtility.Free(handle->buffer, handle->allocator);
            }
            
            handle->buffer = temp;
            handle->capacity = newSize;
        }

        public readonly unsafe byte* GetUnsafePtr()
        {
            return handle->buffer;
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

        public unsafe int CopyTo(byte[] bytes)
        {
            if (bytes == null)
            {
                throw new ArgumentNullException(nameof(bytes));
            }
            
            if (bytes.Length < handle->length)
            {
                throw new ArgumentException("buffer is too small");
            }
            
            fixed (byte* ptr = bytes)
            {
                UnsafeUtility.MemCpy(ptr, handle->buffer, handle->length);
            }
            
            return handle->length;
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