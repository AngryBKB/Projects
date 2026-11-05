using Framework.EntityComponent;
using Framework.Network;

namespace Examples
{
    public class ExampleSession : ExampleSessionBase
    {
        public ExampleSession(NetworkBase network, int channelId, Entity entity) : base(network, channelId, entity)
        {
        }

        protected override bool AcceptReceived(ushort code, object message)
        {
            if (!AllowCurrentConnection(code))
            {
                return false;
            }

            MarkPlayerActivity();
            return true;
        }

        private bool AllowCurrentConnection(ushort code)
        {
            if (code == MessageCode.C2S_Login || code == MessageCode.C2S_Reconnect)
            {
                return true;
            }

            var players = GetComponentInParent<PlayersComponent>();
            if (players == null)
            {
                return true;
            }

            return players.AllowMessage(this);
        }

        private void MarkPlayerActivity()
        {
            var playerComponent = GetComponent<PlayerComponent>();
            var player = playerComponent != null ? playerComponent.player : null;
            if (player == null)
            {
                return;
            }

            var ping = player.GetComponent<PingComponent>();
            if (ping != null)
            {
                ping.NotifyActivity();
            }

            var players = GetComponentInParent<PlayersComponent>();
            if (players != null)
            {
                players.Touch(player);
            }
        }
    }
}
