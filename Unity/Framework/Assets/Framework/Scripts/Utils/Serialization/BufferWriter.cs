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
            if (size < 0)
            {
                throw new ArgumentException("size must be greater than or equal to zero");
            }
            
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
            if (pos < 0)
            {
                throw new ArgumentException("pos must be greater than or equal to zero");
            }

            if (pos > handle->capacity)
            {
                CheckRange(pos - handle->position);
            }

            handle->position = pos;
            if (handle->position > handle->length)
            {
                UnsafeUtility.MemClear(handle->buffer + handle->length, handle->position - handle->length);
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

        public unsafe void Write(in BufferWriter writer)
        {
            if (handle == writer.handle)
            {
                throw new InvalidOperationException("Cannot copy a buffer into itself");
            }
            
            WriteBytes(writer.handle->buffer, writer.handle->length);
        }
        
        private unsafe void WriteBytes(byte* bytes, int size, int offset = 0)
        {
            if (size < 0)
            {
                throw new ArgumentException("size must be greater than or equal to zero");
            }
            
            if (offset < 0)
            {
                throw new ArgumentException("offset must be greater than or equal to zero");
            }
            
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

        public void Write<T>(T[] value) where T : unmanaged
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                Write(value, value.Length, 0);
            }
        }

        public void Write<T>(T[] value, int count, int offset) where T : unmanaged
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                Write(new ArraySegment<T>(value, offset, count));
            }
        }

        public unsafe void Write<T>(ArraySegment<T> value) where T : unmanaged
        {
            var count = value.Count;
            var byteSize = checked(sizeof(T) * count);
            var byteOffset = checked(sizeof(T) * value.Offset);
            CheckRange(checked(sizeof(int) + byteSize));
            Write(count);
            fixed (T* ptr = value.Array)
            {
                WriteBytes((byte*)ptr, byteSize, byteOffset);
            }
        }

        public void Write<T>(NativeArray<T> value) where T : unmanaged
        {
            Write(value, value.Length, 0);
        }

        public unsafe void Write<T>(NativeArray<T> value, int size, int offset) where T : unmanaged
        {
            if (size < 0)
            {
                throw new ArgumentException("size must be greater than or equal to zero");
            }
            
            if (offset < 0)
            {
                throw new ArgumentException("offset must be greater than or equal to zero");
            }
            
            if (size > value.Length - offset)
            {
                throw new ArgumentException("size must be less than or equal to the number of elements in the array");
            }
            
            var byteSize = checked(sizeof(T) * size);
            var byteOffset = checked(sizeof(T) * offset);
            CheckRange(checked(sizeof(int) + byteSize));
            Write(size);
            var ptr = (byte*)value.GetUnsafePtr();
            WriteBytes(ptr, byteSize, byteOffset);
        }
        
        public unsafe void Write(string value)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                var count = value.Length;
                var byteSize = checked(sizeof(char) * count);
                CheckRange(checked(sizeof(int) + byteSize));
                Write(count);
                fixed (char* ptr = value)
                {
                    WriteBytes((byte*)ptr, byteSize);
                }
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
                Write(new ArraySegment<byte>(value));
            }
        }
        
        public void Write(byte[] value, int size, int offset)
        {
            if (value == null)
            {
                Write(0);
            }
            else
            {
                Write(new ArraySegment<byte>(value, offset, size));
            }
        }

        public static unsafe int GetWriteSize<T>() where T : unmanaged
        {
            return sizeof(T);
        }

        public static unsafe int GetWriteSize<T>(T[] value) where T : unmanaged
        {
            return value == null ? sizeof(int) : checked(sizeof(int) + sizeof(T) * value.Length);
        }

        public static int GetWriteSize(string value)
        {
            return value == null ? sizeof(int) : checked(sizeof(int) + value.Length * sizeof(char));
        }
        
        private unsafe void CheckRange(int size)
        {
            var requiredSize = checked(handle->position + size);
            if (requiredSize <= handle->capacity)
            {
                return;
            }

            var newSize = (int)Math.Min(int.MaxValue, Math.Max((long)handle->capacity * 2, requiredSize));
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