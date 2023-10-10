using Framework.Core;

namespace Examples
{
    [Message(1)]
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

    [Message(2)]
    public class S2C_Login : IResponse
    {
        public int rpcId { get; set; }
        public int error { get; set; }
        public Player player;
    }
}