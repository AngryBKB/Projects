using Framework.Core;

namespace Examples
{
    [Message(MessageCode.C2S_Login)]
    public class C2S_Login : IRequest
    {
        public int rpcId { get; set; }
        public string account;
        public string password;
        
        /// <summary>
        /// 0 login
        /// 1 register
        /// </summary>
        public int type;
    }

    [Message(MessageCode.S2C_Login)]
    public class S2C_Login : IResponse
    {
        public int rpcId { get; set; }
        public int error { get; set; }
        public double time;
        public PlayerData player;
    }

    [Message(MessageCode.S_Kicked)]
    public class S_Kicked : IMessage
    {
        
    }
}