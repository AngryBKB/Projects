using System.Collections.Generic;
using System.IO;

namespace Framework.Pool
{
    public class MemoryStreamPool
    {
        private const int DefaultCapacity = 20480;
        
        private readonly int maxCapacity;
        private readonly Queue<MemoryStream> streams = new Queue<MemoryStream>();

        public MemoryStreamPool() : this(DefaultCapacity)
        {
            
        }
        
        public MemoryStreamPool(int capacity)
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
            
            if (streams.Count == 0)
            {
                if (capacity < maxCapacity)
                {
                    capacity = maxCapacity;
                }
                
                return new MemoryStream(capacity);
            }

            return streams.Dequeue();
        }

        public void Release(MemoryStream stream)
        {
            if (stream.Capacity > maxCapacity)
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