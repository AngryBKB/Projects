using System.Net;
using Framework.Core.Game;
using Framework.ECS;
using Framework.Network;

namespace Examples.Lockstep
{
    public class RoomNetworkComponent : NetworkComponent, IAwakeSystem
    {
        public string ip { get; private set; }
        public int port { get; private set; }
        
        public void Awake()
        {
            Setup(NetworkProtocol.Tcp);
            serializer = new MessageSerializer();
            dispatcher = new MessageDispatcher();

            var scene = (Scene) entity.parent;
            var config = scene.config;
            ip = config.ip;

            var room = (Room) entity;
            port = room.id;
            
            var ipEndPoint = new IPEndPoint(IPAddress.Parse(ip), port);
            Accept(ipEndPoint);
        }
    }
}