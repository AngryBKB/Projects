using Framework.Core.Game;
using Framework.Network;
using Framework.EntityComponent;

namespace Examples
{
    [MessageHandler(code = MessageCode.C2S_Login)]
    public class LoginHandler : IRequestHandler
    {
        public async void Run(Session session, ushort code, IRequest request)
        {
            var s2c_login = new S2C_Login();
            s2c_login.rpcId = request.rpcId;

            var playersComponent = session.GetEntity().GetComponentInParent<PlayersComponent>();
            var c2s_login = (C2S_Login)request;

            AccountData accountData;
            if (string.IsNullOrEmpty(c2s_login.token))
            {
                accountData = await playersComponent.TryFindOrCreateAccount(c2s_login.account, c2s_login.password);
                if (accountData == null)
                {
                    s2c_login.error = NetError.ERR_Login_AccountInvalid;
                }

                GameThread.Post(() => FinishLogin(session, s2c_login, accountData));
            }
            else
            {
                accountData = playersComponent.TryFindAccountByToken(c2s_login.token);
                if (accountData == null)
                {
                    s2c_login.error = NetError.ERR_Login_TokenInvalid;
                }

                FinishLogin(session, s2c_login, accountData);
            }
        }
    
        private static void FinishLogin(Session session, S2C_Login s2c_login, AccountData accountData)
        {
            if (!session.isConnect)
            {
                return;
            }
            
            if (accountData != null)
            {
                var playersComponent = session.GetEntity().GetComponentInParent<PlayersComponent>();
                s2c_login.player = accountData.playerData;
                
                var player = playersComponent.FindPlayer(accountData.playerData.id);
                if (player != null)
                {
                    playersComponent.ReplaceWithNewLogin(player);
                }

                s2c_login.reconnectToken = playersComponent.AddPlayer(session, accountData.account, s2c_login.player);
                s2c_login.token = accountData.token;
                s2c_login.time = Time.time;
                s2c_login.timeZoneFromTicks = Time.timeZone.Ticks;
            }
            
            session.Reply(s2c_login);
        }
    }

    [MessageHandler(code = MessageCode.C2S_Rename)]
    public class RenameHandler : RequestHandler<C2S_Rename, S2C_Response>
    {
        protected override void Run(Session session, C2S_Rename request, S2C_Response response)
        {
            var playersComponent = session.GetEntity().GetComponentInParent<PlayersComponent>();
            var player = session.GetComponent<PlayerComponent>().player;
            playersComponent.PlayerRename(player, request.name);
            session.Reply(response);
        }
    }
}
