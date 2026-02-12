using System;
using System.Collections.Generic;
using System.Net;
using kcp2k;

namespace Framework.Network
{
    public class KCPService : Service
    {
        internal KcpServer kcpServer;
        private readonly Dictionary<int, KCPChannel> channels = new Dictionary<int, KCPChannel>();
        private readonly Dictionary<int, int> connectinToChannels = new Dictionary<int, int>();
        
        internal override void Accept(EndPoint point)
        {
            if (kcpServer != null)
            {
                return;
            }

            var config = new KcpConfig(false);
            kcpServer = new KcpServer(OnConnected, OnData, OnDisconnected, OnError, config);

            var ipEndPoint = (IPEndPoint)point;
            kcpServer.Start((ushort)ipEndPoint.Port);
            
            Logger.Log.DebugFormat("start accept {0}", kcpServer.LocalEndPoint);
        }
        
        internal override Channel Connect(EndPoint point)
        {
            var channel = new KCPChannel(this, 1);
            channel.StartConnect(point);
            channels.Add(channel.id, channel);

            return channel;
        }

        public override void Update()
        {
            base.Update();
            if (kcpServer != null)
            {
                kcpServer.Tick();
            }
            
            foreach (var channel in channels.Values)
            {
                channel.Tick();
            }
        }

        private void OnConnected(int connectionId)
        {
            Logger.Log.DebugFormat("accept {0} {1}", kcpServer.LocalEndPoint, kcpServer.GetClientEndPoint(connectionId));
            
            var channel = new KCPChannel(connectionId, this);
            channels.Add(channel.id, channel);
            connectinToChannels.Add(connectionId, channel.id);
            
            OnAccept(channel.id);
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
        
        private bool TryGetChannel(int channelId, out KCPChannel channel)
        {
            var b = channels.TryGetValue(channelId, out var c);
            channel = c;
            return b;
        }
        
        private bool TryGetChannelByConnectionId(int connectionId, out KCPChannel channel)
        {
            if (connectinToChannels.TryGetValue(connectionId, out var channelId))
            {
                return TryGetChannel(channelId, out channel);
            }
            
            channel = null;
            return false;
        }
        
        internal override void RemoveChannel(int channelId)
        {
            channels.Remove(channelId);
        }

        private void OnData(int connectionId, ArraySegment<byte> segment, KcpChannel channel)
        {
            Logger.Log.DebugFormat("OnData, {0}", segment.Count);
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

        public override void Dispose()
        {
            foreach (var channel in channels.Values)
            {
                channel.Dispose();
            }
            
            if (kcpServer != null)
            {
                kcpServer.Stop();
                kcpServer = null;
            }
            
            base.Dispose();
        }
    }
}