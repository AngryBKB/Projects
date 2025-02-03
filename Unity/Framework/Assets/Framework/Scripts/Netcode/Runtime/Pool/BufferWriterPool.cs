using System.Collections.Generic;
using Framework.Serialization;
using Unity.Collections;

namespace Framework.Netcode
{
    public static class BufferPool
    {
        private const int DefaultCapacity = 1024;
        private static readonly List<BufferWriter> writers = new List<BufferWriter>();
        private static readonly List<BufferReader> readers = new List<BufferReader>();
        
        public static BufferWriterPooled GetWriter()
        {
            var writer = GetWriterInternal();
            return new BufferWriterPooled(writer);
        }

        public static BufferWriter GetWriterInternal()
        {
            BufferWriter writer;
            
            var count = writers.Count;
            if (count > 0)
            {
                var last = count - 1;
                writer = writers[last];
                writers.RemoveAt(last);
            }
            else
            {
                writer = new BufferWriter(DefaultCapacity, Allocator.Persistent);
            }

            return writer;
        }
        
        public static BufferReader GetReader()
        {
            BufferReader reader;
            
            var count = readers.Count;
            if (count > 0)
            {
                var last = count - 1;
                reader = readers[last];
                readers.RemoveAt(last);
            }
            else
            {
                reader = new BufferReader(DefaultCapacity, Allocator.Persistent);
            }

            return reader;
        }

        public static void Release(BufferWriter writer)
        {
            writer.Truncate(0);
            writers.Add(writer);
        }

        public static void Release(BufferReader reader)
        {
            reader.Seek(0);
            readers.Add(reader);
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