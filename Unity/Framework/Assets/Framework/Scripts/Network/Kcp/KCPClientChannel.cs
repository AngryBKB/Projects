using System;
using System.Net;
using kcp2k;
using Log = Framework.Logger.Log;

namespace Framework.Network
{
    public class KCPClientChannel : KCPChannel
    {
        private KCPClient kcpClient;
        
        public override EndPoint remoteEndPoint
        {
            get
            {
                if (kcpClient != null)
                {
                    return kcpClient.remoteEndPoint;
                }

                return null;
            }
        }
        
        public KCPClientChannel(Service service) : base(service)
        {
        }

        internal void Connect(EndPoint endPoint)
        {
            Log.DebugFormat("start connect {0}", endPoint);
            
            var config = new KcpConfig(false);
            kcpClient = new KCPClient(OnConnected, OnData, OnDisconnected, OnError, config);
            
            kcpClient.Connect(endPoint);
        }
        
        private void OnConnected()
        {
            isConnect = true;
            service.OnConnect(this);
        }
        
        internal override void Tick()
        {
            if (kcpClient != null)
            {
                kcpClient.Tick();
            }
        }
        
        protected override void SendData(ArraySegment<byte> segment)
        {
            kcpClient.Send(segment, KcpChannel.Reliable);
        }
        
        internal override void OnClose()
        {
            if (kcpClient != null)
            {
                kcpClient.Disconnect();
                kcpClient = null;
            }

            base.OnClose();
        }
    }
}