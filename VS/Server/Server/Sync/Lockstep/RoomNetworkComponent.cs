using System.Net;
using Framework.Core.Game;
using Framework.ECS;

namespace Examples.Lockstep
{
    public class RoomNetworkComponent : NetworkComponent, IAwakeSystem
    {
        public string ip { get; private set; }
        public int port { get; private set; }
        
        public override void Awake()
        {
            base.Awake();
            Setup(NetworkProtocol.Tcp);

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