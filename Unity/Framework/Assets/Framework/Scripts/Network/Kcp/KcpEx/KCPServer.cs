using System;
using System.Net;
using System.Net.Sockets;
using kcp2k;

namespace Framework.Network
{
    public class KCPServer : KcpServer
    {
        public KCPServer(Action<int> onConnected, Action<int, ArraySegment<byte>, KcpChannel> onData, Action<int> onDisconnected, Action<int, ErrorCode, string> onError, KcpConfig config) : base(onConnected, onData, onDisconnected, onError, config)
        {
        }
        
        public void Start(EndPoint endPoint)
        {
            // only start once
            if (socket != null)
            {
                Log.Warning("[KCP] Server: already started!");
                return;
            }

            // listen
            socket = new Socket(endPoint.AddressFamily, SocketType.Dgram, ProtocolType.Udp);
            socket.Bind(endPoint);

            // recv & send are called from main thread.
            // need to ensure this never blocks.
            // even a 1ms block per connection would stop us from scaling.
            socket.Blocking = false;

            // configure buffer sizes
            Common.ConfigureSocketBuffers(socket, config.RecvBufferSize, config.SendBufferSize);
        }
    }
}