using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using Framework.Logger;
using Framework.Pool;

namespace Framework.Network
{
    public class UDPService : Service
    {
        private Socket socket;
        private EndPoint receiveEndPoint;
        private readonly byte[] recvBuffer = new byte[UDPSocket.Mtu];
        private readonly Dictionary<EndPoint, int> endpointToChannels = new Dictionary<EndPoint, int>();

        public override EndPoint localEndPoint
        {
            get
            {
                if (socket != null)
                {
                    return socket.LocalEndPoint;
                }

                return null;
            }
        }

        internal override void Accept(EndPoint endPoint)
        {
            if (socket != null)
            {
                return;
            }

            socket = UDPSocket.Create(endPoint.AddressFamily);
            socket.Bind(endPoint);
            receiveEndPoint = new IPEndPoint(endPoint.AddressFamily == AddressFamily.InterNetworkV6 ? IPAddress.IPv6Any : IPAddress.Any, 0);

            Log.DebugFormat("start accept {0}", socket.LocalEndPoint);
        }

        public override Channel Connect(EndPoint endPoint)
        {
            var channel = new UDPClientChannel(this);
            channel.Connect(endPoint);
            AddChannelInternal(channel);
            return channel;
        }

        public override void Update()
        {
            base.Update();
            ReceiveFrom();

            var allChannels = ListPool<Channel>.Get();
            allChannels.AddRange(channels.Values);
            foreach (var channel in allChannels)
            {
                channel.Tick();
            }

            ListPool<Channel>.Release(allChannels);
        }

        internal void SendTo(EndPoint endPoint, ArraySegment<byte> datagram)
        {
            if (socket == null || endPoint == null)
            {
                return;
            }

            try
            {
                UDPSocket.TrySendTo(socket, datagram, endPoint);
            }
            catch (Exception e)
            {
                Log.Exception(e);
            }
        }

        internal void RemoveEndpoint(EndPoint endPoint)
        {
            if (endPoint != null)
            {
                endpointToChannels.Remove(endPoint);
            }
        }

        private void ReceiveFrom()
        {
            if (socket == null)
            {
                return;
            }

            try
            {
                while (UDPSocket.TryReceiveFrom(socket, recvBuffer, ref receiveEndPoint, out var datagram))
                {
                    OnDatagram(receiveEndPoint, datagram);
                }
            }
            catch (Exception e)
            {
                Log.Exception(e);
            }
        }

        private void OnDatagram(EndPoint endPoint, ArraySegment<byte> datagram)
        {
            if (endpointToChannels.TryGetValue(endPoint, out var channelId))
            {
                if (TryGetChannel(channelId, out var channel) && channel is UDPChannel udpChannel)
                {
                    udpChannel.OnInput(datagram);
                }

                return;
            }

            if (datagram.Count < UDPPeer.HeaderSize || datagram.Array == null || (datagram.Array[datagram.Offset] & UDPPeer.FlagSyn) == 0)
            {
                return;
            }

            var remote = UDPSocket.Clone(endPoint);
            var serverChannel = new UDPServerChannel(this, remote);
            serverChannel.OnAccept();
            endpointToChannels[remote] = serverChannel.id;
            OnAccept(serverChannel);
            serverChannel.OnInput(datagram);
        }

        public override void Close()
        {
            CloseAllChannel(true);

            if (socket != null)
            {
                socket.Close();
                socket = null;
            }

            endpointToChannels.Clear();
            receiveEndPoint = null;
            base.Close();
        }
    }
}
