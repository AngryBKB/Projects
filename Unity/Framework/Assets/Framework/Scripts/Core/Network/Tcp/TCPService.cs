using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;

namespace Framework.Core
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
                synchronizer.Add(new NetSyncArgs() { operation = NetOperation.AcceptEnd });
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
            synchronizer.Add(new NetSyncArgs() { operation = NetOperation.AcceptStart });
        }
        
        internal override void AcceptAsync()
        {
            Log.Debug($"start accept {socket.LocalEndPoint}");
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
                    Log.Debug($"accept {socket.LocalEndPoint} {s.RemoteEndPoint}");
                    var i = NetworkID.GenerateIDSafe();
                    var channel = new TCPChannel(i, s, this);
                    channels.Add(i, channel);
                    OnAccept(i);
                }
                else
                {
                    Log.Error($"accept error {NetError.ERR_TCPAcceptError}");
                }
            }
            else
            {
                Log.Error($"accept error {error}");
            }

            AcceptAsync();
        }
        
        internal override Channel Connect(EndPoint point)
        {
            var i = NetworkID.GenerateIDSafe();
            var channel = new TCPChannel(i, point, this);
            channels.Add(i, channel);

            return channel;
        }

        public override Channel GetChannel(int channelId)
        {
            channels.TryGetValue(channelId, out var channel);
            return channel;
        }

        internal override void Disconnect(int channelId)
        {
            if (channels.TryGetValue(channelId, out var channel))
            {
                Log.Error($"channel disconnect {channel.remoteEndPoint}");

                channels.Remove(channelId);
                channel.Dispose();
            }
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