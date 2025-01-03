using System;
using System.Net;
using Framework.Core;
using Framework.ECS;
using Framework.Logger;
using UnityEngine;
using Framework.Network;
using Framework.Core.Game;

namespace Examples
{
    [DefaultExecutionOrder(-1000)]
    public abstract class Server<T> : MonoSingleton<T> where T : MonoSingleton<T>
    {
        private Entity root;
        private NetworkComponent networkComponent;
        private ServerMode serverMode = ServerMode.None;
        public ISession clientSession { get; private set; }

        public IPAddress serverIp { get; private set; }
        public int serverPort { get; private set; }

        public bool isServer
        {
            get
            {
                return (serverMode & ServerMode.Server) != 0;
            }
        }
        
        public bool isClient
        {
            get
            {
                return (serverMode & ServerMode.Client) != 0;
            }
        }
        
        protected override void Init()
        {
            root = new Entity();
            networkComponent = root.AddComponent<NetworkComponent>();
            networkComponent.Setup(NetworkProtocol.Tcp);
            networkComponent.serializer = new MessageSerializer();
            networkComponent.dispatcher = new MessageDispatcher();
        }

        public void StartServer(string ip, int port)
        {
            if (serverMode != ServerMode.None)
            {
                Log.Error("already start as {0}", serverMode);
                return;
            }
            
            serverMode = ServerMode.Server;
            serverIp = IPAddress.Parse(ip);
            serverPort = port;
            networkComponent.Accept(new IPEndPoint(serverIp, port));
        }

        public void StartHost(string ip, int port, ISession clientSimulateSession = null)
        {
            if (serverMode != ServerMode.None)
            {
                Log.Error("already start as {0}", serverMode);
                return;
            }
            
            serverMode = ServerMode.Host;
            serverIp = IPAddress.Parse(ip);
            serverPort = port;
            networkComponent.Accept(new IPEndPoint(serverIp, port));
            clientSession = clientSimulateSession;
        }

        public void StartClient(string ip, int port)
        {
            StartClient(IPAddress.Parse(ip), port);
        }

        public void StartClient(IPAddress ip, int port)
        {
            if (serverMode != ServerMode.None)
            {
                Log.Error("already start as {0}", serverMode);
                return;
            }
            
            serverMode = ServerMode.Client;
            serverIp = ip;
            serverPort = port;
            clientSession = networkComponent.Connect(new IPEndPoint(ip, port));
            
            clientSession.onDispose += OnClientSessionDispose;
        }

        private void OnClientSessionDispose()
        {
            clientSession = null;
            serverMode = ServerMode.None;
        }

        public virtual void Close()
        {
            if (clientSession != null)
            {
                clientSession.Close();
                clientSession = null;
            }
            
            if (networkComponent != null)
            {
                networkComponent.Close();
            }
        }

        protected virtual void FixedUpdate()
        {
            
        }

        public override void Dispose()
        {
            Close();
            
            if (root != null)
            {
                ObjectBase.Destroy(root);
                root = null;
            }
            
            base.Dispose();
        }
    }

    [Flags]
    public enum ServerMode
    {
        None = 0,
        Server = 1,
        Client = 2,
        Host = Server | Client,
    }
}