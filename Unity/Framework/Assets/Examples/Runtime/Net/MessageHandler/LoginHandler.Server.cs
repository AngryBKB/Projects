#if Server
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

            var playersComponent = session.GetEntityParent().GetComponent<PlayersComponent>();
            var c2s_login = (C2S_Login)request;

            var loginCallback = (AccountData account) =>
            {
                s2c_login.player = account.playerData;
                
                var player = playersComponent.FindPlayer(account.playerData.id);
                if (player != null)
                {
                    player.OnKick();
                }

                s2c_login.token = account.token;
                s2c_login.time = Time.time;
                s2c_login.timeZoneFromTicks = Time.timeZone.Ticks;
                playersComponent.AddPlayer(session, s2c_login.player);
            };

            if (string.IsNullOrEmpty(c2s_login.token))
            {
                var accountData = await playersComponent.TryFindOrCreateAccount(c2s_login.account, c2s_login.password);
                if (accountData != null)
                {
                    loginCallback(accountData);
                }
                else
                {
                    s2c_login.error = NetError.ERR_Login_AccountInvalid;
                }
            }
            else
            {
                var accountData = playersComponent.TryFindAccountByToken(c2s_login.token);
                if (accountData != null)
                {
                    loginCallback(accountData);
                }
                else
                {
                    s2c_login.error = NetError.ERR_Login_TokenInvalid;
                }
            }
            
            session.Reply(s2c_login);
        }
    }

    [MessageHandler(code = MessageCode.C2S_Rename)]
    public class RenameHandler : RequestHandler<C2S_Rename, S2C_Response>
    {
        protected override void Run(Session session, C2S_Rename request, S2C_Response response)
        {
            var playersComponent = session.GetEntityParent().GetComponent<PlayersComponent>();
            var player = session.GetComponent<PlayerComponent>().player;
            playersComponent.PlayerRename(player, request.name);
            session.Reply(response);
        }
    }
}
#endif