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
        public event Action<int> onError;
        public event Action onDispose;

        private bool isClosed;

        public bool isConnect
        {
            get
            {
                return network != null && network.ChannelIsConnect(channelId);
            }
        }

        public Session(NetworkBase network, int channelId)
        {
            this.network = network;
            this.channelId = channelId;
        }

        internal virtual void OnAccept()
        {
            
        }

        internal virtual void OnConnect()
        {
            if (onConnect != null)
            {
                onConnect.Invoke();
            }
        }

        internal void OnDisconnect()
        {
            if (onDisconnect != null)
            {
                onDisconnect.Invoke();
            }
        }

        internal void OnError(int error)
        {
            if (onError != null)
            {
                onError.Invoke(error);
            }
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

        public void ForceUpdate()
        {
            network.Update();
        }

        public void Close()
        {
            network.CloseChannel(channelId);
        }
        
        public virtual void Dispose()
        {
            if (isClosed)
            {
                return;
            }

            isClosed = true;
            channelId = 0;

            //network = null;
            onConnect = null;
            onDisconnect = null;
            onError = null;
            
            if (onDispose != null)
            {
                onDispose.Invoke();
                onDispose = null;
            }
        }
    }
}