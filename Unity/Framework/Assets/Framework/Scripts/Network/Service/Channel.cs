using System.IO;
using System.Net;

namespace Framework.Network
{
    public abstract class Channel
    {
        public int id { get; private set; }
        protected readonly Service service;
        public bool isConnect { get; protected set; }

        public virtual EndPoint remoteEndPoint
        {
            get { return null; }
        }

        internal Channel(Service service)
        {
            id = NetworkID.NextSafe();
            this.service = service;
        }

        internal virtual void Tick()
        {
            
        }
        
        internal virtual void ConnectAsync()
        {
     
        }

        internal virtual void OnConnectComplete()
        {

        }
        
        internal virtual void SendAsync()
        {

        }

        internal virtual void OnSendComplete()
        {
            
        }
        
        internal virtual void ReceiveAsync()
        {
            
        }

        internal virtual void OnReceiveComplete()
        {

        }

        public virtual void Send(Stream stream)
        {

        }

        public virtual void Send(byte[] bytes, int offset, int count)
        {

        }

        internal void Close()
        {
            service.OnDisconnect(this);
            service.RemoveChannelInternal(this);
            OnClose();
        }
        
        internal virtual void OnClose()
        {
            id = 0;
            isConnect = false;
        }
    }
}