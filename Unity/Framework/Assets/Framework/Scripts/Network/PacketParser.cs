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

        private const int DefaultMaxBodySize = 1024 * 1024;
        
        private readonly CircularBuffer buffer;
        private readonly int maxBodySize;
        private const int HeadSize = 4;
        private int headSize;
        private readonly byte[] cache = new byte[HeadSize];
        private PacketState state = PacketState.Head;

        public PacketParser(CircularBuffer buffer, int maxBodySize = DefaultMaxBodySize)
        {
            this.buffer = buffer;
            this.maxBodySize = maxBodySize;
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
                        headSize = ReadInt32LittleEndian(cache);
                        if (headSize <= 0 || headSize > maxBodySize)
                        {
                            throw new InvalidDataException($"invalid packet size:{headSize} max:{maxBodySize}");
                        }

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
            if (num <= 0 || num > maxBodySize)
            {
                throw new InvalidDataException($"invalid packet size:{num} max:{maxBodySize}");
            }

            cache[0] = (byte)(num & 0xff);
            cache[1] = (byte)((num >> 8) & 0xff);
            cache[2] = (byte)((num >> 16) & 0xff);
            cache[3] = (byte)((num >> 24) & 0xff);
            
            return cache;
        }

        private static int ReadInt32LittleEndian(byte[] bytes)
        {
            return bytes[0] | (bytes[1] << 8) | (bytes[2] << 16) | (bytes[3] << 24);
        }
    }
}