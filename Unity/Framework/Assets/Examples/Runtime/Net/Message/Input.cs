using Framework.Core;

namespace Examples
{
    [Message(3)]
    public class C2S_Input : IRequest
    {
        public int rpcId { get; set; }
        public string input { get; set; }
    }

    [Message(4)]
    public class S2C_Input : IResponse
    {
        public int rpcId { get; set; }
        public int error { get; set; }
    }

    [Message(5)]
    public class S_Input : IMessage
    {
        public string input { get; set; }
    }
}