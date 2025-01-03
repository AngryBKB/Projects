using Framework.Core.Game;

namespace Examples
{
    [Message(MessageCode.C2S_Input)]
    public class C2S_Input : IRequest
    {
        public int rpcId { get; set; }
        public string input { get; set; }
    }

    [Message(MessageCode.S2C_Input)]
    public class S2C_Input : IResponse
    {
        public int rpcId { get; set; }
        public int error { get; set; }
        public string message { get; set; }
    }

    [Message(MessageCode.S_Input)]
    public class S_Input : IMessage
    {
        public string input { get; set; }
    }
}