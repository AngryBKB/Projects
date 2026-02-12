using System;
using System.IO;
using System.Net;
using Framework.Logger;
using Framework.Pool;

namespace Framework.Network
{
    public abstract class Service
    {
        public int id { get; private set; }
        public readonly MemoryStreamPool pool = new MemoryStreamPool();
        public event Action<int> onAccept;
        public event Action<int> onConnect;
        public event Action<int, int> onError; 
        public event Action<int, MemoryStream> onRead;

        private readonly NetSynchronizer synchronizer;

        protected Service()
        {
            id = NetworkID.NextSafe();
            synchronizer = new NetSynchronizer(this);
        }
        
        internal virtual void Accept(EndPoint point)
        {
            
        }
        
        internal virtual void AcceptAsync()
        {
            
        }
        
        internal virtual void OnAcceptComplete()
        {
         
        }
        
        internal virtual Channel Connect(EndPoint point)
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

        public virtual Channel GetChannel(int channelId)
        {
            return null;
        }

        public virtual bool TryGetChannel(int channelId, out Channel channel)
        {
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

        internal virtual void OnCloseChannel(int channelId)
        {
            if (TryGetChannel(channelId, out var channel))
            {
                Log.ErrorFormat("channel close, id:{0} address:{1}", channelId, channel.remoteEndPoint);
                RemoveChannel(channelId);
                channel.Dispose();
            }
        }

        internal void OnAccept(int channelId)
        {
            if (onAccept != null)
            {
                onAccept.Invoke(channelId);
            }
        }

        internal void OnConnect(int channelId)
        {
            if (onConnect != null)
            {
                onConnect.Invoke(channelId);
            }
        }

        internal virtual void RemoveChannel(int channelId)
        {
            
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
        
        public virtual void Dispose()
        {
            Log.Debug("service dispose");

            id = 0;
            pool.Dispose();
        }
    }
}