using System.Collections.Generic;
using System.IO;

namespace Framework.Core
{
    public class StreamPool
    {
        private const int DefaultCapacity = 2048;
        
        private readonly int maxCapacity;
        private readonly Queue<MemoryStream> streams = new Queue<MemoryStream>();

        public StreamPool() : this(DefaultCapacity)
        {
            
        }
        
        public StreamPool(int capacity)
        {
            if (capacity < 0)
            {
                maxCapacity = DefaultCapacity;
            }
            else
            {
                maxCapacity = capacity;
            }
        }

        public MemoryStream Get()
        {
            return Get(maxCapacity);
        }
        
        public MemoryStream Get(int capacity)
        {
            if (capacity > maxCapacity)
            {
                return new MemoryStream(capacity);
            }

            if (capacity < maxCapacity)
            {
                capacity = maxCapacity;
            }
            
            if (streams.Count == 0)
            {
                return new MemoryStream(capacity);
            }

            return streams.Dequeue();
        }

        public void Release(MemoryStream stream)
        {
            if (stream.Capacity > maxCapacity)
            {
                stream.Dispose();
                return;
            }
            
            stream.Seek(0, SeekOrigin.Begin);
            stream.SetLength(0);

            streams.Enqueue(stream);
        }

        public void Dispose()
        {
            while (true)
            {
                if (streams.TryDequeue(out var stream))
                {
                    stream.Dispose();
                }
                else
                {
                    break;
                }
            }
        }
    }
}