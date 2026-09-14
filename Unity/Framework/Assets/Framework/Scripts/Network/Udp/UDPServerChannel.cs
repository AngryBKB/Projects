using System;
using System.Net;

namespace Framework.Network
{
    public class UDPServerChannel : UDPChannel
    {
        private readonly UDPService udpService;
        private IPEndPoint remote;

        public override EndPoint remoteEndPoint
        {
            get { return remote; }
        }

        internal UDPServerChannel(UDPService udpService, IPEndPoint remote) : base(udpService)
        {
            this.udpService = udpService;
            this.remote = remote;
        }

        internal void OnAccept()
        {
            peer = new UDPPeer(SendRaw, OnPayload, OnPeerConnected, OnPeerDisconnected, OnWindowAvailable);
            isConnect = true;
        }

        internal override void Tick()
        {
            if (peer != null)
            {
                peer.Tick();
            }
        }

        private void SendRaw(ArraySegment<byte> datagram)
        {
            udpService.SendTo(remote, datagram);
        }

        internal override void OnClose()
        {
            base.OnClose();

            var point = remote;
            remote = null;
            udpService.RemoveEndpoint(point);
        }
    }
}
