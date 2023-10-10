using System;
using System.IO;
using System.Net;
using System.Net.Sockets;

namespace Framework.Core
{
    public class TCPChannel : Channel
    {
        private Socket socket;
        private readonly SocketAsyncEventArgs sendArgs = new SocketAsyncEventArgs();
        private readonly SocketAsyncEventArgs receiveArgs = new SocketAsyncEventArgs();
        private readonly CircularBuffer sendBuffer = new CircularBuffer();
        private readonly CircularBuffer receiveBuffer = new CircularBuffer();
        private readonly PacketParser parser;
        private readonly EndPoint point;

        public sealed override bool isConnect { get; protected set; }
        public int error { get; private set; }
        private bool isSending;

        public EndPoint remoteEndPoint
        {
            get
            {
                if (point != null)
                {
                    return point;
                }

                if (socket != null)
                {
                    return socket.RemoteEndPoint;
                }
                
                return null;
            }
        }

        private TCPChannel(int id, Service service) : base(id, service)
        {
            parser = new PacketParser(receiveBuffer);
            sendArgs.Completed += OnComplete;
            receiveArgs.Completed += OnComplete;
        }
        
        public TCPChannel(int id, Socket socket, Service service) : this(id, service)
        {
            this.socket = socket;

            isConnect = true;
            service.OnConnect(id);
            
            service.synchronizer.Add(new NetSyncArgs(){operation = NetOperation.SendStart, id = id});
            service.synchronizer.Add(new NetSyncArgs(){operation = NetOperation.ReceiveStart, id = id});
        }

        public TCPChannel(int id, EndPoint endPoint, Service service) : this(id, service)
        {
            socket = new Socket(endPoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
            point = endPoint;

            
            isConnect = false;

            service.synchronizer.Add(new NetSyncArgs(){operation = NetOperation.ConnetStart, id = id});
        }

        private void OnComplete(object sender, SocketAsyncEventArgs a)
        {
            var operation = a.LastOperation;
            if (operation == SocketAsyncOperation.Connect)
            {
                service.synchronizer.Add(new NetSyncArgs(){operation = NetOperation.ConnectEnd, id = id});
            }
            else if (operation == SocketAsyncOperation.Send)
            {
                service.synchronizer.Add(new NetSyncArgs(){operation = NetOperation.SendEnd, id = id});
            }
            else if (operation == SocketAsyncOperation.Receive)
            {
                service.synchronizer.Add(new NetSyncArgs(){operation = NetOperation.ReceiveEnd, id = id});
            }
        }

        internal override void ConnectAsync()
        {
            Log.Debug($"start connect {point}");

            sendArgs.RemoteEndPoint = point;
            if (socket.ConnectAsync(sendArgs))
            {
                return;
            }

            OnConnectCompelete();
        }

        internal override void OnConnectCompelete()
        {
            if (socket == null)
            {
                return;
            }

            var err = sendArgs.SocketError;
            if (err != SocketError.Success)
            {
                Log.Error($"connect error {err}");
                Error((int)err);                
                return;
            }

            Log.Debug($"connect {sendArgs.RemoteEndPoint}");

            service.OnConnect(id);

            isConnect = true;
            sendArgs.RemoteEndPoint = null;
            service.synchronizer.Add(new NetSyncArgs(){operation = NetOperation.SendStart, id = id});
            service.synchronizer.Add(new NetSyncArgs(){operation = NetOperation.ReceiveStart, id = id});
        }

        public override void Send(Stream stream)
        {
            var bites = parser.Bit((int)(stream.Length - stream.Position));
            sendBuffer.Write(bites, 0, bites.Length);
            sendBuffer.Write(stream);
            service.synchronizer.Add(new NetSyncArgs(){operation = NetOperation.SendStart, id = id});
        }

        public override void Send(byte[] bytes)
        {
            var bits = parser.Bit(bytes.Length);
            sendBuffer.Write(bits, 0, bits.Length);
            sendBuffer.Write(bytes, 0, bytes.Length);
            service.synchronizer.Add(new NetSyncArgs(){operation = NetOperation.SendStart, id = id});
        }

        internal override void SendAsync()
        {
            if (!isConnect || isSending)
            {
                return;
            }

            while (true)
            {
                if (socket == null)
                {
                    break;
                }
                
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
            
                //Log.Debug("start send");

                try
                {
                    sendArgs.SetBuffer(sendBuffer.first, sendBuffer.firstIndex, size);
                    if (socket.SendAsync(sendArgs))
                    {
                        isSending = true;
                        break;
                    }
            
                    HandleSend();
                }
                catch (Exception e)
                {
                    Log.Exception(e);
                    Error(NetError.ERR_TCPSendError);
                }
            }
        }

        internal override void OnSendComplete()
        {
            //Log.Debug("send complete");
            HandleSend();
            isSending = false;
            service.synchronizer.Add(new NetSyncArgs(){operation = NetOperation.SendStart, id = id});
        }

        private void HandleSend()
        {
            if (socket == null)
            {
                return;
            }

            var err = sendArgs.SocketError;
            if (err != SocketError.Success)
            {
                Error((int)err);
                return;
            }

            var count = sendArgs.BytesTransferred;
            if (count == 0)
            {
                Error(NetError.ERR_TCPSendError);
                return;
            }

            sendBuffer.AddFirstIndex(count);            
        }

        internal override void ReceiveAsync()
        {
            //Log.Debug("start receive");

            while (true)
            {
                if (socket == null)
                {
                    break;
                }

                try
                {
                    receiveArgs.SetBuffer(receiveBuffer.last, receiveBuffer.lastIndex, sendBuffer.chunkSize - receiveBuffer.lastIndex);
                    if (socket.ReceiveAsync(receiveArgs))
                    {
                        break;
                    }
            
                    HandleReceive();
                }
                catch (Exception e)
                {
                    Log.Exception(e);
                    Error(NetError.ERR_TCPReceiveError);
                }
            }
        }

        internal override void OnReceiveComplete()
        {
            //Log.Debug("receive complete");

            HandleReceive();
            service.synchronizer.Add(new NetSyncArgs(){operation = NetOperation.ReceiveStart, id = id});
        }

        private void HandleReceive()
        {
            if (socket == null)
            {
                return;
            }

            if (receiveArgs.SocketError != SocketError.Success)
            {
                Error((int)receiveArgs.SocketError);
                return;
            }

            if (receiveArgs.BytesTransferred == 0)
            {
                Error(NetError.ERR_TCPReceiveError);
                return;
            }
            
            receiveBuffer.AddLastIndex(receiveArgs.BytesTransferred);
            Read();
        }

        private void Read()
        {
            while (true)
            {
                if (socket == null)
                {
                    return;
                }
                
                try
                {
                    var stream = service.pool.Get();
                    bool success = parser.Read(stream);
                    if (success)
                    {
                        service.OnRead(id, stream);
                    }
                    
                    service.pool.Release(stream);

                    if (!success)
                    {
                        break;
                    }
                }
                catch (Exception e)
                {
                    Log.Exception(e);
                    Error(NetError.ERR_TCPReadError);
                }
            }
        }

        private void Error(int err)
        {
            Log.Error($"channel error {err}");
            error = err;
            service.Disconnect(id);
        }

        internal void Dispose()
        {
            if (socket != null)
            {
                socket.Close();
                socket = null;
            }
            
            sendArgs.Dispose();
            receiveArgs.Dispose();

            sendBuffer.Dispose();
            receiveBuffer.Dispose();
            
            isConnect = false;
        }
    }
}