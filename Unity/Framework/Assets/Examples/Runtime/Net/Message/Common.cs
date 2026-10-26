using Framework.Core.Game;

namespace Examples
{
    [Message(code = MessageCode.S2C_Response)]
    public class S2C_Response : IResponse
    {
        public int rpcId { get; set; }
        public int error { get; set; }
    }
}