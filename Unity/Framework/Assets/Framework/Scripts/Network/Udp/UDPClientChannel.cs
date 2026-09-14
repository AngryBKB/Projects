using System;
using System.Net;
using System.Net.Sockets;
using Framework.Logger;

namespace Framework.Network
{
    public class UDPClientChannel : UDPChannel
    {
        private Socket socket;
        private readonly byte[] recvBuffer = new byte[UDPSocket.Mtu];

        public override EndPoint remoteEndPoint
        {
            get
            {
                if (socket != null)
                {
                    return socket.RemoteEndPoint;
                }

                return null;
            }
        }

        internal UDPClientChannel(Service service) : base(service)
        {
        }

        internal void Connect(EndPoint endPoint)
        {
            Log.DebugFormat("start connect {0}", endPoint);

            socket = UDPSocket.Create(endPoint.AddressFamily);
            socket.Connect(endPoint);

            peer = new UDPPeer(SendRaw, OnPayload, OnClientConnected, OnPeerDisconnected, OnWindowAvailable);
            peer.Connect();
        }

        internal override void Tick()
        {
            if (socket == null || peer == null)
            {
                return;
            }

            try
            {
                while (UDPSocket.TryReceive(socket, recvBuffer, out var datagram))
                {
                    peer.OnInput(datagram);
                }
            }
            catch (Exception e)
            {
                Log.Exception(e);
                Error(NetError.ERR_UDPReceiveError);
                return;
            }

            peer.Tick();
        }

        private void OnClientConnected()
        {
            OnPeerConnected();
            service.OnConnect(this);
        }

        private void SendRaw(ArraySegment<byte> datagram)
        {
            if (socket == null)
            {
                return;
            }

            try
            {
                UDPSocket.TrySend(socket, datagram);
            }
            catch (Exception e)
            {
                Log.Exception(e);
                Error(NetError.ERR_UDPSendError);
            }
        }

        internal override void OnClose()
        {
            base.OnClose();

            if (socket != null)
            {
                try
                {
                    socket.Close();
                }
                catch (Exception e)
                {
                    Log.Exception(e);
                }

                socket = null;
            }
        }
    }
}
