using System.Collections.Generic;
using System.IO;

namespace Framework.Pool
{
    public class MemoryStreamPool
    {
        private const int DefaultStreamCapacity = 20480;
        private const int DefaultMaxSize = 1024;

        private readonly int maxSize;
        private readonly int streamCapacity;
        private readonly Queue<MemoryStream> streams = new Queue<MemoryStream>();

        public MemoryStreamPool() : this(DefaultMaxSize, DefaultStreamCapacity)
        {
            
        }
        
        public MemoryStreamPool(int maxSize, int streamCapacity)
        {
            if (streamCapacity <= 0)
            {
                streamCapacity = DefaultStreamCapacity;
            }

            this.streamCapacity = streamCapacity;
            
            if (maxSize <= 0)
            {
                maxSize = DefaultMaxSize;
            }
            
            this.maxSize = maxSize;
        }

        public MemoryStream Get()
        {
            return Get(streamCapacity);
        }
        
        public MemoryStream Get(int capacity)
        {
            if (capacity > streamCapacity)
            {
                return new MemoryStream(capacity);
            }
            
            if (streams.Count == 0)
            {
                if (capacity < streamCapacity)
                {
                    capacity = streamCapacity;
                }
                
                return new MemoryStream(capacity);
            }

            return streams.Dequeue();
        }

        public void Release(MemoryStream stream)
        {
            if (stream.Capacity > streamCapacity || streams.Count >= maxSize)
            {
                stream.Close();
                return;
            }
            
            stream.SetLength(0);
            streams.Enqueue(stream);
        }

        public void Dispose()
        {
            foreach (var stream in streams)
            {
                stream.Close();
            }
            
            streams.Clear();
        }
    }
}