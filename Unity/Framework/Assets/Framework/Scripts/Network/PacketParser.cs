using System;
using System.IO;

namespace Framework.Network
{
    public class PacketParser
    {
        public enum PacketState
        {
            Head,
            Body,
        }
        
        private readonly CircularBuffer buffer;
        private const int HeadSize = 4;
        private int headSize;
        private readonly byte[] cache = new byte[HeadSize];
        private PacketState state = PacketState.Head;

        public PacketParser(CircularBuffer buffer)
        {
            this.buffer = buffer;
        }

        public bool Read(Stream stream)
        {
            while (true)
            {
                switch (state)
                {
                    case PacketState.Head:
                    {
                        if (buffer.length < HeadSize)
                        {
                            return false;
                        }

                        _ = buffer.Read(cache, 0, HeadSize);
                        headSize = BitConverter.ToInt32(cache, 0);
                        state = PacketState.Body;
                    }
                        break;
                    case PacketState.Body:
                    {
                        if (buffer.length < headSize)
                        {
                            return false;
                        }

                        _ = buffer.Read(stream, headSize);
                        stream.Seek(0, SeekOrigin.Begin);
                        state = PacketState.Head;
                        return true;
                    }
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }

        public byte[] Bit(int num)
        {
            cache[0] = (byte)(num & 0xff);
            cache[1] = (byte)((num >> 8) & 0xff);
            cache[2] = (byte)((num >> 16) & 0xff);
            cache[3] = (byte)((num >> 24) & 0xff);
            
            return cache;
        }
    }
}