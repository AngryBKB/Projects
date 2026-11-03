using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using Framework.Logger;

namespace Framework.Network
{
    public class TCPService : Service
    {
        private Socket socket;
        private SocketAsyncEventArgs acceptArgs;

        public override EndPoint localEndPoint
        {
            get
            {
                if (socket != null)
                {
                    return socket.LocalEndPoint;
                }
                
                return null;
            }
        }

        public TCPService()
        {
            acceptArgs = new SocketAsyncEventArgs();
            acceptArgs.Completed += OnCompleted;
        }
        
        internal override void Accept(EndPoint endPoint)
        {
            if (socket != null)
            {
                return;
            }

            socket = new Socket(endPoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
            socket.Bind(endPoint);
            socket.Listen(1000);

            AddNetSync(NetOperation.AcceptStart);
        }

        private void OnCompleted(object sender, SocketAsyncEventArgs args)
        {
            if (socket == null)
            {
                return;
            }

            if (args.LastOperation == SocketAsyncOperation.Accept)
            {
                AddNetSync(NetOperation.AcceptEnd);
            }
        }
        
        public override void Update()
        {
            base.Update();
            CheckConnectTimeouts();
        }

        private void CheckConnectTimeouts()
        {
            if (channels.Count == 0)
            {
                return;
            }

            List<int> timedOut = null;
            var now = TcpSettings.NowMs();
            foreach (var pair in channels)
            {
                if (pair.Value is TCPChannel tcp && tcp.IsConnectTimedOut(now))
                {
                    if (timedOut == null)
                    {
                        timedOut = new List<int>();
                    }

                    timedOut.Add(pair.Key);
                }
            }

            if (timedOut == null)
            {
                return;
            }

            foreach (var id in timedOut)
            {
                if (channels.TryGetValue(id, out var channel) && channel is TCPChannel tcp)
                {
                    tcp.FailConnectTimeout();
                }
            }
        }

        public override Channel Connect(EndPoint endPoint)
        {
            var channel = new TCPChannel(this);
            channel.Connect(endPoint);
            AddChannelInternal(channel);

            return channel;
        }
        
        internal override void AcceptAsync()
        {
            Log.DebugFormat("start accept {0}", socket.LocalEndPoint);
            acceptArgs.AcceptSocket = null;
            if (socket.AcceptAsync(acceptArgs))
            {
                return;
            }

            OnAcceptComplete();
        }

        internal override void OnAcceptComplete()
        {
            if (socket == null)
            {
                return;
            }

            var error = acceptArgs.SocketError;
            if (error == SocketError.Success)
            {
                var acceptSocket = acceptArgs.AcceptSocket;
                if (acceptSocket != null)
                {
                    var channel = new TCPChannel(this);
                    channel.OnAccept(acceptSocket);
                    OnAccept(channel);
                }
                else
                {
                    Log.ErrorFormat("accept error {0}", NetError.ERR_TCPAcceptError);
                }
            }
            else
            {
                Log.ErrorFormat("accept error {0}", error);
            }

            AcceptAsync();
        }

        public override void Close()
        {
            var args = acceptArgs;
            acceptArgs = null;
            if (args != null)
            {
                args.Completed -= OnCompleted;
                if (args.AcceptSocket != null)
                {
                    args.AcceptSocket.Close();
                    args.AcceptSocket = null;
                }
            }

            CloseAllChannel(true);

            var listen = socket;
            socket = null;
            if (listen != null)
            {
                listen.Close();
            }

            if (args != null)
            {
                args.Dispose();
            }

            base.Close();
        }
    }
}