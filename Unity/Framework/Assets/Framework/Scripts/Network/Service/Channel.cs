using System.IO;
using System.Net;

namespace Framework.Network
{
    public abstract class Channel
    {
        public int id { get; protected set; }
        protected readonly Service service;
        public virtual bool isConnect { get; protected set; }

        public virtual EndPoint remoteEndPoint
        {
            get { return null; }
        }

        protected Channel(int id, Service service)
        {
            this.id = id;
            this.service = service;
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

        internal virtual void Dispose()
        {
            
        }
    }
}