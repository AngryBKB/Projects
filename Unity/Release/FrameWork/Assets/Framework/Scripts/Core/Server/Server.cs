using System;
using System.Net;
using System.Net.Sockets;

namespace Framework.Core
{
    public class Server : Singleton<Server>
    {
        private Socket socket;
        private EndPoint remoteEP;
        private byte[] buffer;

        private Server()
        {
        }

        public override void Awake()
        {
            socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        }

        public void Connect(string ip, int port)
        {
            buffer = new byte[10240];
            remoteEP = new IPEndPoint(IPAddress.Parse(ip), port);
            SendMessage(new NetMessage(NetDefs.CONNECT_SERVER));
            ReceiveMessage();
        }

        public void SendMessage(NetMessage message)
        {
            int length = message.Serialize(out var bytes);
            socket.SendTo(bytes, 0, length, SocketFlags.None, remoteEP);
        }

        public void ReceiveMessage()
        {
            socket.BeginReceiveFrom(buffer, 0, buffer.Length, SocketFlags.None, ref remoteEP, OnReceiveMessage, null);
        }

        private void OnReceiveMessage(IAsyncResult ar)
        {
            int length = socket.EndReceiveFrom(ar, ref remoteEP);
            NetMessage message = NetMessage.Deserialize(buffer, length);
            Log.Debug(message.DString());

            ReceiveMessage();
        }

        //private void 
    }
}