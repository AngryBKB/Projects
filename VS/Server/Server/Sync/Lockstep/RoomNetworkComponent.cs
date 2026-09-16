using System.Net;
using Framework.Network;

namespace Examples.Lockstep
{
    public class RoomNetworkComponent : NetworkComponent
    {
        public string ip { get; private set; }
        public int port { get; private set; }
        
        public override void Awake()
        {
            base.Awake();
            Setup(Game.globalOptions.protocol);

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