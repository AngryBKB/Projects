using Framework.Core.Game;

namespace Examples
{
    [Message(code = MessageCode.C2S_Ping)]
    public class C2S_Ping : IRequest
    {
        public int rpcId { get; set; }
        public double clientTime;
        public float ping;
    }
    
    [Message(code = MessageCode.S2C_Ping)]
    public class S2C_Ping : IResponse
    {
        public int rpcId { get; set; }
        public int error { get; set; }
        public double clientTime;
        public double serverTime;
    }
}