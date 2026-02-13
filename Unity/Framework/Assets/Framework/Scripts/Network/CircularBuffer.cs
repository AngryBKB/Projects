using System;
using System.Collections.Generic;
using System.IO;
using Framework.Logger;

namespace Framework.Network
{
    public class CircularBuffer
    {
        public const int DefaultChunkSize = 2048;
        
        public int chunkSize;
        public int firstIndex;
        public int lastIndex;
        private byte[] lastBuffer;
        private readonly Queue<byte[]> bufferQueue = new Queue<byte[]>();
        private readonly Queue<byte[]> bufferCache = new Queue<byte[]>();

        public CircularBuffer() : this(DefaultChunkSize)
        {
            
        }
        
        public CircularBuffer(int size)
        {
            chunkSize = size;
            AddLast();
        }

        public int length
        {
            get
            {
                var count = bufferQueue.Count;
                if (count == 0)
                {
                    return 0;
                }

                var n = (count - 1) * chunkSize - firstIndex + lastIndex;
                return n;
            }
        }

        public byte[] first
        {
            get
            {
                if (bufferQueue.Count == 0)
                {
                    AddLast();
                }

                return bufferQueue.Peek();
            }
        }

        public byte[] last
        {
            get
            {
                if (bufferQueue.Count == 0)
                {
                    AddLast();
                }

                return lastBuffer;
            }
        }

        public void Write(Stream stream)
        {
            var count = (int)(stream.Length - stream.Position);
            var alreadyCopyCount = 0;
            while (alreadyCopyCount < count)
            {
                var copyCount = chunkSize - lastIndex;
                var leftCount = count - alreadyCopyCount;
                if (copyCount > leftCount)
                {
                    copyCount = leftCount;
                }
                
                _ = stream.Read(lastBuffer, lastIndex, copyCount);
                
                lastIndex += copyCount;
                alreadyCopyCount += copyCount;
                
                if (lastIndex == chunkSize)
                {
                    AddLast();
                }
            }
        }

        public void Write(byte[] bytes, int offset, int count)
        {
            var alreadyCopyCount = 0;
            while (alreadyCopyCount < count)
            {
                var copyCount = chunkSize - lastIndex;
                var leftCount = count - alreadyCopyCount;
                if (copyCount > leftCount)
                {
                    copyCount = leftCount;
                }

                Array.Copy(bytes, offset + alreadyCopyCount, lastBuffer, lastIndex, copyCount);
                lastIndex += copyCount;
                alreadyCopyCount += copyCount;
                
                if (lastIndex == chunkSize)
                {
                    AddLast();
                }
            }
        }

        public int Read(Stream stream, int count)
        {
            if (length < count)
            {
                count = length;
            }
            
            var alreadyCopyCount = 0;
            while (alreadyCopyCount < count)
            {
                var copyCount = chunkSize - firstIndex;
                var leftCount = count - alreadyCopyCount;
                if (copyCount > leftCount)
                {
                    copyCount = leftCount;
                }

                stream.Write(first, firstIndex, copyCount);

                firstIndex += copyCount;
                alreadyCopyCount += copyCount;
                
                if (firstIndex == chunkSize)
                {
                    RemoveFirst();
                }
            }

            return count;
        }

        public int Read(byte[] bytes, int offset, int count)
        {
            if (bytes.Length < offset + count)
            {
                throw new ArgumentException();
            }
            
            if (bytes.Length < count)
            {
                count = bytes.Length;
            }

            if (length < count)
            {
                count = length;
            }
            
            var alreadyCopyCount = 0;
            while (alreadyCopyCount < count)
            {
                var copyCount = chunkSize - firstIndex;
                var leftCount = count - alreadyCopyCount;
                if (copyCount > leftCount)
                {
                    copyCount = leftCount;
                }

                Array.Copy(first, firstIndex, bytes, offset + alreadyCopyCount, copyCount);

                firstIndex += copyCount;
                alreadyCopyCount += copyCount;
                
                if (firstIndex == chunkSize)
                {
                    RemoveFirst();
                }
            }

            return count;
        }

        private void AddLast()
        {
            if (bufferCache.Count > 0)
            {
                lastBuffer = bufferCache.Dequeue();
            }
            else
            {
                lastBuffer = new byte[chunkSize];
            }

            lastIndex = 0;
            bufferQueue.Enqueue(lastBuffer);
        }

        private void RemoveFirst()
        {
            bufferCache.Enqueue(bufferQueue.Dequeue());
            firstIndex = 0;
        }

        public void Dispose()
        {
            chunkSize = 0;
            firstIndex = 0;
            lastIndex = 0;
            lastBuffer = null;
            bufferQueue.Clear();
            bufferCache.Clear();
        }

        public void AddFirstIndex(int index)
        {
            firstIndex += index;
            if (firstIndex == chunkSize)
            {
                RemoveFirst();
            }
            else if (firstIndex > chunkSize)
            {
                Log.ErrorFormat("firstIndex > chunkSize!!!");
            }
        }

        public void AddLastIndex(int index)
        {
            lastIndex += index;
            if (lastIndex == chunkSize)
            {
                AddLast();
            }
            else if (lastIndex > chunkSize)
            {
                Log.ErrorFormat("lastIndex > chunkSize!!!");
            }
        }
    }
}