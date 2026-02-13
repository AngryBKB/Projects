using System;
using System.IO;
using kcp2k;
using Log = Framework.Logger.Log;

namespace Framework.Network
{
    public abstract class KCPChannel : Channel
    {
        private CircularBuffer sendBuffer;
        private CircularBuffer receiveBuffer;
        private PacketParser parser;

        internal KCPChannel(Service service) : base(service)
        {
            sendBuffer = new CircularBuffer();
            receiveBuffer = new CircularBuffer();
            parser = new PacketParser(receiveBuffer);
        }

        internal override void Tick()
        {

        }
        
        public override void Send(byte[] bytes, int offset, int count)
        {
            var bits = parser.Bit(count);
            sendBuffer.Write(bits, 0, bits.Length);
            sendBuffer.Write(bytes, offset, count);
            
            service.AddNetSync(NetOperation.SendStart, id);
        }

        public override void Send(Stream stream)
        {
            var bites = parser.Bit((int)(stream.Length - stream.Position));
            sendBuffer.Write(bites, 0, bites.Length);
            sendBuffer.Write(stream);
            
            service.AddNetSync(NetOperation.SendStart, id);
        }
        
        internal override void SendAsync()
        {
            while (isConnect)
            {
                var count = sendBuffer.length;
                if (count == 0)
                {
                    break;
                }
                
                var size = sendBuffer.chunkSize - sendBuffer.firstIndex;
                if (size > count)
                {
                    size = count;
                }
            
                var segment = new ArraySegment<byte>(sendBuffer.first, sendBuffer.firstIndex, size);
                SendData(segment);
                
                sendBuffer.AddFirstIndex(size);
            }
            
            service.AddNetSync(NetOperation.SendStart, id);
        }

        protected virtual void SendData(ArraySegment<byte> segment)
        {
            
        }

        internal void OnData(ArraySegment<byte> segment, KcpChannel channel)
        {
            receiveBuffer.Write(segment.Array, segment.Offset, segment.Count);
            Read();
        }
        
        private void Read()
        {
            while (isConnect)
            {
                var stream = service.pool.Get();

                try
                {
                    var success = parser.Read(stream);
                    if (success)
                    {
                        service.OnRead(id, stream);
                    }

                    if (!success)
                    {
                        break;
                    }
                }
                catch (Exception e)
                {
                    Log.Exception(e);
                    Error(NetError.ERR_KCPReadError);
                }
                finally
                {
                    service.pool.Release(stream);
                }
            }
        }

        internal void OnDisconnected()
        {
            service.CloseChannel(id, false);
        }

        internal void OnError(ErrorCode error, string reason)
        {
            Error((int)error, reason);
        }
        
        private void Error(int error, string reason = "")
        {
            Log.ErrorFormat("channel error {0} {1}", error, reason);
            service.OnError(id, error);
            service.CloseChannel(id, false);
        }
        
        internal override void OnClose()
        {
            sendBuffer.Dispose();
            sendBuffer = null;

            receiveBuffer.Dispose();
            receiveBuffer = null;

            parser = null;
            
            base.OnClose();
        }
    }
}