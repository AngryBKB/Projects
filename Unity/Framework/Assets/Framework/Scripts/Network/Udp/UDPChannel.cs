using System;
using System.IO;
using Framework.Logger;

namespace Framework.Network
{
    public abstract class UDPChannel : Channel
    {
        private CircularBuffer sendBuffer;
        private CircularBuffer receiveBuffer;
        private PacketParser parser;
        internal UDPPeer peer;

        internal UDPChannel(Service service) : base(service)
        {
            sendBuffer = new CircularBuffer();
            receiveBuffer = new CircularBuffer();
            parser = new PacketParser(receiveBuffer);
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
            if (peer == null || !peer.isConnected)
            {
                return;
            }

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

                if (size > UDPPeer.MaxPayload)
                {
                    size = UDPPeer.MaxPayload;
                }

                var segment = new ArraySegment<byte>(sendBuffer.first, sendBuffer.firstIndex, size);
                if (!peer.TrySendPayload(segment))
                {
                    break;
                }

                sendBuffer.AddFirstIndex(size);
            }
        }

        internal void OnInput(ArraySegment<byte> datagram)
        {
            if (peer != null)
            {
                peer.OnInput(datagram);
            }
        }

        protected void OnPayload(ArraySegment<byte> payload)
        {
            receiveBuffer.Write(payload.Array, payload.Offset, payload.Count);
            Read();
        }

        protected void OnPeerConnected()
        {
            isConnect = true;
            service.AddNetSync(NetOperation.SendStart, id);
        }

        protected void OnPeerDisconnected()
        {
            service.CloseChannel(id, false);
        }

        protected void OnWindowAvailable()
        {
            service.AddNetSync(NetOperation.SendStart, id);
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
                    Error(NetError.ERR_UDPReadError);
                }
                finally
                {
                    service.pool.Release(stream);
                }
            }
        }

        protected void Error(int error, string reason = "")
        {
            Log.ErrorFormat("channel error {0} {1}", error, reason);
            service.OnError(id, error);
            service.CloseChannel(id, false);
        }

        internal override void OnClose()
        {
            if (peer != null)
            {
                peer.Disconnect(false);
                peer = null;
            }

            sendBuffer.Dispose();
            sendBuffer = null;

            receiveBuffer.Dispose();
            receiveBuffer = null;

            parser = null;

            base.OnClose();
        }
    }
}
