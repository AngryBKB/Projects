using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using Framework.Logger;

namespace Framework.Network
{
    public class TCPChannel : Channel
    {
        private Socket socket;
        private SocketAsyncEventArgs sendArgs = new SocketAsyncEventArgs();
        private SocketAsyncEventArgs receiveArgs = new SocketAsyncEventArgs();
        private CircularBuffer sendBuffer = new CircularBuffer();
        private CircularBuffer receiveBuffer = new CircularBuffer();
        private PacketParser parser;
        private EndPoint point;

        public sealed override bool isConnect { get; protected set; }
        public int error { get; private set; }
        private bool isSending;

        public override EndPoint remoteEndPoint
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
            
            service.AddNetSync(NetOperation.SendStart, id);
            service.AddNetSync(NetOperation.ReceiveStart, id);
        }

        public TCPChannel(int id, EndPoint endPoint, Service service) : this(id, service)
        {
            socket = new Socket(endPoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
            point = endPoint;
            isConnect = false;

            service.AddNetSync(NetOperation.ConnectStart, id);
        }

        private void OnComplete(object sender, SocketAsyncEventArgs args)
        {
            var operation = args.LastOperation;
            if (operation == SocketAsyncOperation.Connect)
            {
                service.AddNetSync(NetOperation.ConnectEnd, id);
            }
            else if (operation == SocketAsyncOperation.Send)
            {
                service.AddNetSync(NetOperation.SendEnd, id);
            }
            else if (operation == SocketAsyncOperation.Receive)
            {
                service.AddNetSync(NetOperation.ReceiveEnd, id);
            }
        }

        internal override void ConnectAsync()
        {
            Log.DebugFormat("start connect {0}", point);

            sendArgs.RemoteEndPoint = point;
            if (socket.ConnectAsync(sendArgs))
            {
                return;
            }

            OnConnectComplete();
        }

        internal override void OnConnectComplete()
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

            Log.DebugFormat("connect {0}", sendArgs.RemoteEndPoint);

            service.OnConnect(id);

            isConnect = true;
            sendArgs.RemoteEndPoint = null;
            service.AddNetSync(NetOperation.SendStart, id);
            service.AddNetSync(NetOperation.ReceiveStart, id);
        }

        public override void Send(Stream stream)
        {
            var bites = parser.Bit((int)(stream.Length - stream.Position));
            sendBuffer.Write(bites, 0, bites.Length);
            sendBuffer.Write(stream);
            service.AddNetSync(NetOperation.SendStart, id);
        }

        public override void Send(byte[] bytes, int offset, int count)
        {
            var bits = parser.Bit(count);
            sendBuffer.Write(bits, 0, bits.Length);
            sendBuffer.Write(bytes, offset, count);
            service.AddNetSync(NetOperation.SendStart, id);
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
            service.AddNetSync(NetOperation.SendStart, id);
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
            service.AddNetSync(NetOperation.ReceiveStart, id);
        }

        private void HandleReceive()
        {
            if (socket == null)
            {
                return;
            }

            var err = receiveArgs.SocketError;
            if (err != SocketError.Success)
            {
                Error((int)err);
                return;
            }

            var count = receiveArgs.BytesTransferred;
            if (count == 0)
            {
                Error(NetError.ERR_TCPReceiveError);
                return;
            }

            receiveBuffer.AddLastIndex(count);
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
                    Error(NetError.ERR_TCPReadError);
                }
                finally
                {
                    service.pool.Release(stream);
                }
            }
        }

        private void Error(int err)
        {
            Log.ErrorFormat("channel error {0}", err);
            error = err;
            service.OnError(id, err);
        }

        internal override void Dispose()
        {
            id = 0;
            
            if (socket != null)
            {
                try
                {
                    if (socket.Connected)
                    {
                        socket.Shutdown(SocketShutdown.Both);
                    }
                
                    socket.Close();
                }
                catch (Exception e)
                {
                    Log.Exception(e);
                }
 
                socket = null;
            }
            
            sendArgs.Completed -= OnComplete;
            receiveArgs.Completed -= OnComplete;
            
            sendArgs.Dispose();
            sendArgs = null;

            receiveArgs.Dispose();
            receiveArgs = null;

            sendBuffer.Dispose();
            sendBuffer = null;

            receiveBuffer.Dispose();
            receiveBuffer = null;

            parser = null;
            point = null;
            
            isConnect = false;
        }
    }
}