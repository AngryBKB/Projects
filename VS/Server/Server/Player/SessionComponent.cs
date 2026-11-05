using Framework.EntityComponent;
using Framework.Network;

namespace Examples
{
    public class SessionComponent : SessionComponentBase
    {
        protected override void OnDisconnect()
        {
            var networkSession = session as Session;
            var players = session.GetComponentInParent<PlayersComponent>();
            players.OnConnectionLost(networkSession);
        }
    }
}
