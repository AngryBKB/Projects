using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using Framework.Logger;
using Framework.Pool;

namespace Framework.Network
{
    public abstract class Service
    {
        public int id { get; private set; }
        public MemoryStreamPool pool;
        public event Action<int> onAccept;
        public event Action<int> onConnect;
        public event Action<int> onDisconnect;
        public event Action<int, int> onError; 
        public event Action<int, MemoryStream> onRead;

        private NetSynchronizer synchronizer;

        protected readonly Dictionary<int, Channel> channels = new Dictionary<int, Channel>();
        
        public virtual EndPoint localEndPoint { get; }
        
        protected Service()
        {
            id = NetworkID.NextSafe();
            pool = new MemoryStreamPool();
            synchronizer = new NetSynchronizer(this);
            
            Log.Debug("service create");
        }

        internal void Accept(string address, int port)
        {
            Accept(new IPEndPoint(IPAddress.Parse(address), port));
        }
        
        internal virtual void Accept(EndPoint endPoint)
        {
            
        }
        
        internal virtual void AcceptAsync()
        {
            
        }
        
        internal virtual void OnAcceptComplete()
        {
         
        }
        
        public virtual Channel Connect(string address, int port)
        {
            return Connect(new IPEndPoint(IPAddress.Parse(address), port));
        }
        
        public virtual Channel Connect(EndPoint endPoint)
        {
            return null;
        }

        public virtual void Update()
        {
            synchronizer.Update();
        }

        public void Send(int channelId, byte[] bytes, int offset, int count)
        {
            if (TryGetChannel(channelId, out var channel))
            {
                channel.Send(bytes, offset, count);
            }
        }
        
        public void Send(int channelId, Stream stream)
        {
            if (TryGetChannel(channelId, out var channel))
            {
                channel.Send(stream);
            }
        }

        public bool CheckIsConnect(int channelId)
        {
            if (TryGetChannel(channelId, out var channel))
            {
                return channel.isConnect;
            }
            
            return false;
        }
        
        public virtual Channel GetChannel(int channelId)
        {
            channels.TryGetValue(channelId, out var channel);
            return channel;
        }

        public virtual bool TryGetChannel(int channelId, out Channel channel)
        {
            if (channelId > 0)
            {
                return channels.TryGetValue(channelId, out channel);
            }
            
            channel = null;
            return false;
        }
        
        internal virtual void CloseChannel(int channelId, bool immediate)
        {
            if (immediate)
            {
                OnCloseChannel(channelId);
            }
            else
            {
                AddNetSync(NetOperation.CloseChannel, channelId);
            }
        }

        public void CloseAllChannel(bool immediate)
        {
            var allChannels = ListPool<Channel>.Get();
            allChannels.AddRange(channels.Values);
            foreach (var channel in allChannels)
            {
                CloseChannel(channel.id, immediate);
            }

            ListPool<Channel>.Release(allChannels);
        }

        internal virtual void OnCloseChannel(int channelId)
        {
            if (TryGetChannel(channelId, out var channel))
            {
                if (channel is TCPChannel)
                {
                    Log.DebugFormat("channel close, id:{0} address:{1}", channelId, channel.remoteEndPoint);
                }
                else
                {
                    Log.ErrorFormat("channel close, id:{0} address:{1}", channelId, channel.remoteEndPoint);
                }
                RemoveChannelInternal(channel); 
                OnDisconnect(channel);
                channel.OnClose();
            }
        }

        internal void OnAccept(Channel channel)
        {
            Log.DebugFormat("accept {0} {1}", localEndPoint, channel.remoteEndPoint);

            AddChannelInternal(channel);
            
            if (onAccept != null)
            {
                onAccept.Invoke(channel.id);
            }
        }

        internal void OnConnect(Channel channel)
        {
            Log.DebugFormat("connect {0}", channel.remoteEndPoint);
            
            if (onConnect != null)
            {
                onConnect.Invoke(channel.id);
            }
        }

        private void OnDisconnect(Channel channel)
        {
            Log.DebugFormat("Service OnDisconnect:{0} {1}", channel.id, channel.remoteEndPoint);
            if (onDisconnect != null)
            {
                onDisconnect.Invoke(channel.id);
            }
        }

        internal void AddChannelInternal(Channel channel)
        {
            channels.Add(channel.id, channel);
        }

        private void RemoveChannelInternal(Channel channel)
        {
            channels.Remove(channel.id);
        }
        
        internal void OnRead(int channelId, MemoryStream stream)
        {
            if (onRead != null)
            {
                onRead.Invoke(channelId, stream);
            }
        }

        internal void OnError(int channelId, int error)
        {
            if (onError != null)
            {
                onError.Invoke(channelId, error);
            }
        }

        internal void AddNetSync(NetOperation netOperation, int netId = 0)
        {
            synchronizer.Add(new NetSyncArgs(netOperation, netId));
        }
        
        public virtual void Close()
        {
            Log.Debug("service close");

            id = 0;
            pool.Dispose();
            pool = null;
            
            synchronizer.Dispose();
            synchronizer = null;

            channels.Clear();
            onAccept = null;
            onConnect = null;
            onDisconnect = null;
            onError = null;
            onRead = null;
        }
    }
}