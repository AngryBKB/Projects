using System;
using System.Net;
using Framework.Network;

namespace Framework.Netcode
{
    public class NetworkConnectionManager
    {
        private NetworkBase network;
        public string disconnectReason { get; internal set; }
        
        public ConnectionData connectionData = ConnectionData.defaultConnectionData;

        public event Action<int> onConnected;
        public event Action<int, byte[], int, int> onDataReceived;
        public event Action<int> onDisconnected;
        
        internal void Initialize(NetworkProtocol protocol)
        {
            disconnectReason = null;

            network = new NetworkImpl(this);
            network.Setup(protocol);
        }

        public void StartServer()
        {
            network.Accept(connectionData.GetIPEndPoint());
        }

        public void StartClient()
        {
            network.Connect(connectionData.GetIPEndPoint());
        }

        internal void Update()
        {
            network.Update();
        }
        
        internal void OnSessionAccept(int channelId)
        {
            OnSessionConnect(channelId);
        }

        internal void OnSessionConnect(int channelId)
        {
            if (onConnected != null)
            {
                onConnected.Invoke(channelId);
            }
        }

        internal void OnSessionReceive(int channelId, byte[] payload, int offset, int count)
        {
            if (onDataReceived != null)
            {
                onDataReceived.Invoke(channelId, payload, offset, count);
            }
        }

        internal void OnSessionDisconnect(int channelId)
        {
            if (onDisconnected != null)
            {
                onDisconnected.Invoke(channelId);
            }
        }
        
        internal void DisconnectChannel(int channelId)
        {
            network.CloseChannel(channelId);
        }

        public void Send(int channelId, byte[] payload, int offset, int count)
        {
            network.Send(channelId, payload, offset, count);
        }

        public void Shutdown()
        {
            if (network != null)
            {
                network.Close();
                network = null;
            }

            connectionData = ConnectionData.defaultConnectionData;

            onConnected = null;
            onDataReceived = null;
            onDisconnected = null;
        }
    }

    public readonly struct ConnectionData
    {
        public readonly IPAddress ip;
        public readonly int port;
        
        public static ConnectionData defaultConnectionData = Parse("127.0.0.1", 44444);

        public static ConnectionData Parse(string ip, int port)
        {
            return new ConnectionData(ip, port);
        }

        public static ConnectionData Parse(IPAddress ip, int port)
        {
            return new ConnectionData(ip, port);
        }
        
        public ConnectionData(string ip, int port) : this(IPAddress.Parse(ip), port)
        {
        }

        public ConnectionData(IPAddress ip, int port)
        {
            this.ip = ip;
            this.port = port;
        }

        public IPEndPoint GetIPEndPoint()
        {
            return new IPEndPoint(ip, port);
        }
    }
}