using System;
using System.Net;
using System.Net.Sockets;
using kcp2k;

namespace Framework.Network
{
    public class KCPClient : KcpClient
    {
        public KCPClient(Action onConnected, Action<ArraySegment<byte>, KcpChannel> onData, Action onDisconnected, Action<ErrorCode, string> onError, KcpConfig config) : base(onConnected, onData, onDisconnected, onError, config)
        {
        }
        
        public void Connect(EndPoint endPoint)
        {
            if (connected)
            {
                Log.Warning("[KCP] Client: already connected!");
                return;
            }

            // create fresh peer for each new session
            // client doesn't need secure cookie.
            Reset(config);

            Log.Info($"[KCP] Client: connect to {endPoint}");

            // create socket
            remoteEndPoint = endPoint;
            socket = new Socket(remoteEndPoint.AddressFamily, SocketType.Dgram, ProtocolType.Udp);
            active = true;

            // recv & send are called from main thread.
            // need to ensure this never blocks.
            // even a 1ms block per connection would stop us from scaling.
            socket.Blocking = false;

            // configure buffer sizes
            Common.ConfigureSocketBuffers(socket, config.RecvBufferSize, config.SendBufferSize);

            // bind to endpoint so we can use send/recv instead of sendto/recvfrom.
            socket.Connect(remoteEndPoint);

            // immediately send a hello message to the server.
            // server will call OnMessage and add the new connection.
            // note that this still has cookie=0 until we receive the server's hello.
            SendHello();
        }
    }
}