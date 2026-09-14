using System;
using System.Net;
using kcp2k;

namespace Framework.Network
{
    public class KCPServerChannel : KCPChannel
    {
        private int connectionId;
        private KcpServer kcpServer;
        
        public override EndPoint remoteEndPoint
        {
            get
            {
                if (connectionId != 0)
                {
                    return kcpServer.GetClientEndPoint(connectionId);
                }

                return null;
            }
        }
        
        public KCPServerChannel(KcpServer kcpServer, Service service) : base(service)
        {
            this.kcpServer = kcpServer;
        }
        
        internal void OnAccept(int acceptConnectionId)
        {
            connectionId = acceptConnectionId;
            isConnect = true;
        }
        
        protected override void SendData(ArraySegment<byte> segment)
        {
            kcpServer.Send(connectionId, segment, KcpChannel.Reliable);
        }
        
        internal override void OnClose()
        {
            var server = kcpServer;
            var id = connectionId;
            kcpServer = null;
            connectionId = 0;

            if (server != null)
            {
                server.Disconnect(id);
            }

            base.OnClose();
        }
    }
}