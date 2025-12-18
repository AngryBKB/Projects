using System;
using System.Collections.Generic;
using Framework.Serialization;
using Unity.Collections;

namespace Framework.Netcode
{
    public static class BufferPool
    {
        private const int DefaultCapacity = 4096;
        private static readonly List<BufferWriter> writers = new List<BufferWriter>();
        private static readonly List<BufferReader> readers = new List<BufferReader>();
        
        public static BufferWriterPooled GetWriter()
        {
            var writer = GetWriterInternal();
            return new BufferWriterPooled(writer);
        }

        public static BufferWriter GetWriterInternal(int capacity = 0)
        {
            BufferWriter writer;
            
            var count = writers.Count;
            if (capacity < DefaultCapacity && count > 0)
            {
                var last = count - 1;
                writer = writers[last];
                writer.Truncate(0);
                writers.RemoveAt(last);
            }
            else
            {
                writer = new BufferWriter(Math.Max(capacity, DefaultCapacity), Allocator.Persistent);
            }

            return writer;
        }
        
        public static BufferReader GetReaderInternal(int capacity = 0)
        {
            BufferReader reader;
            
            var count = readers.Count;
            if (capacity < DefaultCapacity && count > 0)
            {
                var last = count - 1;
                reader = readers[last];
                reader.Seek(0);
                readers.RemoveAt(last);
            }
            else
            {
                reader = new BufferReader(Math.Max(capacity, DefaultCapacity), Allocator.Persistent);
            }

            return reader;
        }

        public static void Release(in BufferWriter writer)
        {
            if (writer.isValid)
            {
                writers.Add(writer);
            }
        }

        public static void Release(in BufferReader reader)
        {
            if (reader.isValid)
            {
                readers.Add(reader);
            }
        }
        
        public static void Clear()
        {
            foreach (var writer in writers)
            {
                writer.Dispose();
            }
            
            writers.Clear();

            foreach (var reader in readers)
            {
                reader.Dispose();
            }
            
            readers.Clear();
        }
    }
}