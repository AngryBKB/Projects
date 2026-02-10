using System;
using System.IO;

namespace Framework.Network
{
    public abstract class Session
    {
        protected NetworkBase network;
        public int channelId { get; private set; }
        protected int rpcId;

        public event Action onConnect;
        public event Action onDisconnect;
        public event Action onDispose;

        private bool isClosed;
        
        public bool isConnect { get; private set; }

        public Session(NetworkBase network, int channelId)
        {
            this.network = network;
            this.channelId = channelId;
            isConnect = false;
        }

        public void Send(MemoryStream stream)
        {
            network.Send(channelId, stream);
        }
        
        public void Send(byte[] payload)
        {
            network.Send(channelId, payload);
        }

        public void Send(byte[] payload, int offset, int count)
        {
            network.Send(channelId, payload, offset, count);
        }

        public abstract void OnReceive(byte[] payload, int offset, int count);

        internal virtual void OnAccept()
        {
            isConnect = true;
        }

        internal virtual void OnConnect()
        {
            isConnect = true;
            if (onConnect != null)
            {
                onConnect.Invoke();
            }
        }

        internal void OnDisconnect()
        {
            isConnect = false;
            if (onDisconnect != null)
            {
                onDisconnect.Invoke();
            }
        }

        public void ForceUpdate()
        {
            network.Update();
        }

        public void Close()
        {
            OnDisconnect();
            network.CloseChannel(channelId);
        }
        
        public virtual void Dispose()
        {
            if (isClosed)
            {
                return;
            }

            isClosed = true;
            if (onDispose != null)
            {
                onDispose.Invoke();
            }
            
            channelId = 0;
            network = null;
            isConnect = false;
            onConnect = null;
            onDisconnect = null;
            onDispose = null;
        }
    }
}