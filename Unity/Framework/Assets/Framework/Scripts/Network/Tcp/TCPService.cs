using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using Framework.Logger;

namespace Framework.Network
{
    public class TCPService : Service
    {
        private Socket socket;
        private SocketAsyncEventArgs acceptArgs = new SocketAsyncEventArgs();
        private readonly Dictionary<int, TCPChannel> channels = new Dictionary<int, TCPChannel>();
        
        public TCPService(int id) : base(id)
        {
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

        internal override void Accept(EndPoint point)
        {
            if (socket != null)
            {
                return;
            }

            socket = new Socket(point.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
            socket.Bind(point);
            socket.Listen(1000);

            acceptArgs.Completed += OnCompleted;
            AddNetSync(NetOperation.AcceptStart);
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
                var s = acceptArgs.AcceptSocket;
                if (s != null)
                {
                    Log.DebugFormat("accept {0} {1}", socket.LocalEndPoint, s.RemoteEndPoint);
                    var i = NetworkID.NextSafe();
                    var channel = new TCPChannel(i, s, this);
                    channel.StartTransmission();
                    channels.Add(i, channel);
                    OnAccept(i);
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
        
        internal override Channel Connect(EndPoint point)
        {
            var i = NetworkID.NextSafe();
            var channel = new TCPChannel(i, point, this);
            channel.StartConnect();
            channels.Add(i, channel);

            return channel;
        }

        public override Channel GetChannel(int channelId)
        {
            channels.TryGetValue(channelId, out var channel);
            return channel;
        }

        public override bool TryGetChannel(int channelId, out Channel channel)
        {
            var b = channels.TryGetValue(channelId, out var c);
            channel = c;
            return b;
        }

        internal override void RemoveChannel(int channelId)
        {
            channels.Remove(channelId);
        }

        public override void Dispose()
        {
            id = 0;
            
            if (socket != null)
            {
                socket.Close();
                socket = null;
            }
            
            acceptArgs.Completed -= OnCompleted;
            acceptArgs.Dispose();
            acceptArgs = null;
            
            foreach (var channel in channels.Values)
            {
                channel.Dispose();
            }
            
            channels.Clear();

            base.Dispose();
        }
    }
}