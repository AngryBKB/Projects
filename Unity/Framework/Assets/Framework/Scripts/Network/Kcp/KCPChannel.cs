using System;
using System.IO;
using System.Net;
using kcp2k;

namespace Framework.Network
{
    public class KCPChannel : Channel
    {
        private int connectionId;
        private KcpClient kcpClient;
        
        private CircularBuffer sendBuffer = new CircularBuffer();
        private CircularBuffer receiveBuffer = new CircularBuffer();
        private PacketParser parser;

        public override bool isConnect
        {
            get
            {
                if (connectionId != 0)
                {
                    return true;
                }
                
                if (kcpClient != null)
                {
                    return kcpClient.connected;
                }
                
                return false;
            }
        }

        public override EndPoint remoteEndPoint
        {
            get
            {
                if (connectionId != 0)
                {
                    var kcpService = (KCPService)service;
                    return kcpService.kcpServer.GetClientEndPoint(connectionId);
                }
                
                if (kcpClient != null)
                {
                    return kcpClient.remoteEndPoint;
                }

                return null;
            }
        }

        private KCPChannel(Service service) : base(service)
        {
            parser = new PacketParser(receiveBuffer);
        }
        
        public KCPChannel(Service service, int a) : this(service)
        {
            var config = new KcpConfig(false);
            kcpClient = new KcpClient(OnConnected, OnData, OnDisconnected, OnError, config);
        }

        public KCPChannel(int connectionId, Service service) : this(service)
        {
            this.connectionId = connectionId;
        }

        public void StartConnect(EndPoint endPoint)
        {
            Logger.Log.DebugFormat("start connect {0}", endPoint);
            
            var ipEndPoint = (IPEndPoint)endPoint;
            kcpClient.Connect(ipEndPoint.Address.ToString(), (ushort)ipEndPoint.Port);
        }

        public void Tick()
        {
            if (kcpClient != null)
            {
                kcpClient.Tick();
            }
        }
        
        public override void Send(byte[] bytes, int offset, int count)
        {
            var bits = parser.Bit(count);
            sendBuffer.Write(bits, 0, bits.Length);
            sendBuffer.Write(bytes, offset, count);
            
            SendAsync();
        }

        public override void Send(Stream stream)
        {
            var bites = parser.Bit((int)(stream.Length - stream.Position));
            sendBuffer.Write(bites, 0, bites.Length);
            sendBuffer.Write(stream);

            SendAsync();
        }
        
        internal override void SendAsync()
        {
            while (connectionId != 0 || kcpClient != null)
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
                if (kcpClient != null)
                {
                    kcpClient.Send(segment, KcpChannel.Reliable);
                }
                else
                {
                    Console.WriteLine("send SendAsync");
                    ((KCPService)service).kcpServer.Send(connectionId, segment, KcpChannel.Reliable);
                }
                
                sendBuffer.AddFirstIndex(count);
            }
        }

        private void OnConnected()
        {
            Logger.Log.DebugFormat("connect {0}", kcpClient.remoteEndPoint);
            service.OnConnect(id);
        }

        internal void OnData(ArraySegment<byte> segment, KcpChannel channel)
        {
            receiveBuffer.Write(segment.Array, segment.Offset, segment.Count);
            Read();
        }
        
        private void Read()
        {
            Logger.Log.DebugFormat("read, {0}, {1}", connectionId, kcpClient);
            while (connectionId != 0 || kcpClient != null)
            {
                var stream = service.pool.Get();

                try
                {
                    var success = parser.Read(stream);
                    if (success)
                    {
                        Logger.Log.DebugFormat("OnRead");
                        service.OnRead(id, stream);
                    }

                    if (!success)
                    {
                        break;
                    }
                }
                catch (Exception e)
                {
                    Logger.Log.Exception(e);
                    Error(NetError.ERR_TCPReadError);
                }
                finally
                {
                    service.pool.Release(stream);
                }
            }
        }

        internal void OnDisconnected()
        {
            
        }

        internal void OnError(ErrorCode error, string reason)
        {
            Error((int)error);
        }
        
        private void Error(int error)
        {
            Logger.Log.ErrorFormat("channel error {0}", error);
            service.OnError(id, error);
        }

        internal override void Dispose()
        {
            if (kcpClient != null)
            {
                kcpClient.Disconnect();
                kcpClient = null;
            }

            connectionId = 0;
            base.Dispose();
        }
    }
}