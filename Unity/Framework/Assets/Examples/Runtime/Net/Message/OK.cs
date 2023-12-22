using Framework.Core;

namespace Examples
{
    [Message(MessageCode.S2C_OK)]
    public class S2C_OK : IResponse
    {
        public int rpcId { get; set; }
        public int error { get; set; }
    }
}