using System.Threading.Tasks;
using Framework.Core;

namespace Examples
{
#if Server
    [Message(MessageCode.C2S_Login, MessageAttribute.Type.Handler)]
    public partial class LoginHandler : IRequestHandler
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
                var player = new Player();
                player.AddComponent<PlayerComponent>().player = s2c_login.player;
                player.AddComponent<NetComponent>().Set(session);
                Players.AddPlayer(new Player(), session);
            }
            
            session.Reply(s2c_login);
        }
        
        public static async Task HandleLogin(C2S_Login c2s_login, S2C_Login s2c_login)
        {
            var player = await AccountHelper.GetPlayer(c2s_login.account, c2s_login.password);
            if (player != null)
            {
                s2c_login.player = player;
            }
            else
            {
                s2c_login.error = NetError.ERR_Login_AccountInvalid;
            }
        }
    
        public static async Task HandleRgister(C2S_Login c2s_login, S2C_Login s2c_login)
        {
            var player = await AccountHelper.CreatePlayer(c2s_login.account, c2s_login.password);
            if (player != null)
            {
                s2c_login.player = player;       
            }
            else
            {
                s2c_login.error = NetError.ERR_Login_AccountExist;
            }
        }
    }
#endif
}