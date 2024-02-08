#if Server
using System.Threading.Tasks;
#endif
using Framework.Core;

namespace Examples
{
#if Server
    [Message(MessageCode.C2S_Login, MessageAttribute.Type.Handler)]
    public class LoginHandler : IRequestHandler
    {
        public async void Run(Session session, IRequest request)
        {
            var s2c_login = new S2C_Login();
            s2c_login.rpcId = request.rpcId;

            var c2s_login = (C2S_Login)request;
            if (c2s_login.type == 0)
            {
                await HandleLogin(c2s_login, s2c_login);
            }
            else if (c2s_login.type == 1)
            {
                await HandleRgister(c2s_login, s2c_login);
            }
            else
            {
                s2c_login.error = NetError.ERR_Login_TypeInvalid;
            }

            if (s2c_login.error == 0)
            {
                var players = session.parent.GetComponent<PlayersComponent>();
                var player = players.FindPlayer(s2c_login.player.id);
                if (player != null)
                {
                    player.OnKick();
                }

                s2c_login.time = Time.time;
                players.AddPlayer(session, s2c_login.player);
            }
            
            session.Reply(s2c_login);
        }
        
        public static async Task HandleLogin(C2S_Login c2s_login, S2C_Login s2c_login)
        {
            var account = await AccountHelper.GetAccount(c2s_login.account, c2s_login.password);
            if (account != null)
            {
                s2c_login.player = new PlayerData()
                {
                    id = account.id,
                    name = account.name,
                    exp = account.exp,
                };
            }
            else
            {
                s2c_login.error = NetError.ERR_Login_AccountInvalid;
            }
        }
    
        public static async Task HandleRgister(C2S_Login c2s_login, S2C_Login s2c_login)
        {
            var account = await AccountHelper.CreateAccount(c2s_login.account, c2s_login.password);
            if (account != null)
            {
                s2c_login.player = new PlayerData()
                {
                    id = account.id,
                    name = account.name,
                    exp = account.exp,
                };       
            }
            else
            {
                s2c_login.error = NetError.ERR_Login_AccountExist;
            }
        }
    }
#else
    [Message(MessageCode.S_Kicked, MessageAttribute.Type.Handler)]
    public class LoginHandler : IMessageHandler
    {
        public void Run(Session session, IMessage message)
        {
            Confirm.Show(GameEntry.localization.Get("Tips_Kicked"), _ =>
            {
                GameEntry.procedure.current.Dispose();
                LoginProcedure.ExitTo().Forget();
            }, false);
        }
    }
#endif
}
