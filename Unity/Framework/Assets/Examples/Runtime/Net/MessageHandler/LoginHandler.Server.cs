#if Server
using Framework.Core.Game;
using Framework.Network;
using Framework.ECS;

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
            if (c2s_login.type == 0)
            {
                if (playersComponent.TryFindAccount(c2s_login.account, out var account))
                {
                    if (account.password == c2s_login.password)
                    {
                        s2c_login.player = account.playerData;
                    }
                    else
                    {
                        s2c_login.error = NetError.ERR_Login_AccountInvalid;
                    }
                }
                else
                {
                    s2c_login.error = NetError.ERR_Login_AccountInvalid;
                }
            }
            else if (c2s_login.type == 1)
            {
                var account = await playersComponent.CreateAccount(c2s_login.account, c2s_login.password);
                if (account != null)
                {
                    s2c_login.player = account.playerData;
                }
                else
                {
                    s2c_login.error = NetError.ERR_Login_AccountExist;
                }
            }
            else
            {
                s2c_login.error = NetError.ERR_Login_TypeInvalid;
            }

            if (s2c_login.error == 0)
            {
                var player = playersComponent.FindPlayer(s2c_login.player.id);
                if (player != null)
                {
                    player.OnKick();
                }

                s2c_login.time = Time.time;
                playersComponent.AddPlayer(session, s2c_login.player);
            }
            
            session.Reply(s2c_login);
        }
    }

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