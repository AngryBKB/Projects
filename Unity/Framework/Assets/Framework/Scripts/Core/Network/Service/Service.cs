using System.IO;
using System.Net;

namespace Framework.Core
{
    public abstract class Service
    {
        public int id { get; }
        public readonly StreamPool pool = new StreamPool();
        public event Callback<Service, int> onAccept;
        public event Callback<Service, int> onConnect;
        public event Callback<Service, int, MemoryStream> onRead;
        public event Callback<Service, int> onDisconnect;

        public readonly NetSynchronizer synchronizer;

        protected Service(int id)
        {
            this.id = id;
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

        public void Send(int channelId, byte[] bytes)
        {
            var channel = GetChannel(channelId);
            if (channel != null)
            {
                channel.Send(bytes);
            }
        }

        public void Send(int channelId, Stream stream)
        {
            var channel = GetChannel(channelId);
            if (channel != null)
            {
                channel.Send(stream);
            }
        }

        public virtual Channel GetChannel(int channelId)
        {
            return null;
        }
        
        internal virtual void Disconnect(int channelId)
        {
            
        }

        internal void OnAccept(int channelId)
        {
            if (onAccept != null)
            {
                onAccept.Invoke(this, channelId);
            }
        }

        internal void OnConnect(int channelId)
        {
            if (onConnect != null)
            {
                onConnect.Invoke(this, channelId);
            }
        }
        
        internal void OnRead(int channelId, MemoryStream stream)
        {
            if (onRead != null)
            {
                onRead.Invoke(this, channelId, stream);
            }
        }

        internal void OnDisconnect(int channelId)
        {
            if (onDisconnect != null)
            {
                onDisconnect.Invoke(this, channelId);
            }
        }

        public virtual void Dispose()
        {
            pool.Dispose();
        }
    }
}