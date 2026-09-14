using System;
using System.Collections.Generic;
using System.Net;
using Framework.Pool;
using kcp2k;

namespace Framework.Network
{
    public class KCPService : Service
    {
        private KCPServer kcpServer;
        private readonly Dictionary<int, int> connectionToChannels = new Dictionary<int, int>();

        public override EndPoint localEndPoint
        {
            get
            {
                if (kcpServer != null)
                {
                    return kcpServer.LocalEndPoint;
                }
                
                return null;
            }
        }

        internal override void Accept(EndPoint endPoint)
        {
            if (kcpServer != null)
            {
                return;
            }

            var config = new KcpConfig(false);
            kcpServer = new KCPServer(OnConnected, OnData, OnDisconnected, OnError, config);

            kcpServer.Start(endPoint);
            
            Logger.Log.DebugFormat("start accept {0}", kcpServer.LocalEndPoint);
        }
        
        public override Channel Connect(EndPoint endPoint)
        {
            var channel = new KCPClientChannel(this);
            channel.Connect(endPoint);
            AddChannelInternal(channel);

            return channel;
        }

        public override void Update()
        {
            base.Update();
            if (kcpServer != null)
            {
                kcpServer.Tick();
            }

            var allChannels = ListPool<Channel>.Get();
            allChannels.AddRange(channels.Values);
            foreach (var channel in allChannels)
            {
                channel.Tick();
            }

            ListPool<Channel>.Release(allChannels);
        }

        private void OnConnected(int connectionId)
        {
            var channel = new KCPServerChannel(kcpServer, this);
            channel.OnAccept(connectionId);
            connectionToChannels[connectionId] = channel.id;
            
            OnAccept(channel);
        }
        
        private bool TryGetChannel(int channelId, out KCPChannel kcpChannel)
        {
            if (TryGetChannel(channelId, out Channel channel))
            {
                kcpChannel = (KCPChannel)channel;
                return true;
            }
            
            kcpChannel = null;
            return false;
        }
        
        private bool TryGetChannelByConnectionId(int connectionId, out KCPChannel kcpChannel)
        {
            if (connectionToChannels.TryGetValue(connectionId, out var channelId))
            {
                return TryGetChannel(channelId, out kcpChannel);
            }
            
            kcpChannel = null;
            return false;
        }

        private void OnData(int connectionId, ArraySegment<byte> segment, KcpChannel channel)
        {
            if (TryGetChannelByConnectionId(connectionId, out var kcpChannel))
            {
                kcpChannel.OnData(segment, channel);
            }
        }

        private void OnDisconnected(int connectionId)
        {
            if (TryGetChannelByConnectionId(connectionId, out var kcpChannel))
            {
                kcpChannel.OnDisconnected();
            }
        }

        private void OnError(int connectionId, ErrorCode error, string reason)
        {
            if (TryGetChannelByConnectionId(connectionId, out var kcpChannel))
            {
                kcpChannel.OnError(error, reason);
            }
        }

        internal void RemoveConnectionId(int connectionId)
        {
            connectionToChannels.Remove(connectionId);
        }

        public override void Close()
        {
            CloseAllChannel(false);
            
            if (kcpServer != null)
            {
                kcpServer.Stop();
                kcpServer = null;
            }
            
            base.Close();
        }
    }
}