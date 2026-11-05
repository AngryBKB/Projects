using Framework.Network;
using Framework.Core.Game;

namespace Examples
{
    [MessageHandler(code = MessageCode.S_Kicked)]
    public class LoginHandler : IMessageHandler
    {
        public void Run(Session session, ushort code, IMessage message)
        {
            var connection = Player.current.GetComponent<ClientConnection>();
            if (connection != null)
            {
                connection.NotifyKicked();
            }
        }
    }
}
