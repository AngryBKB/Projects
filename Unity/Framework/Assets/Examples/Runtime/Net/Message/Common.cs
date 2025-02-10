using Framework.Core.Game;

namespace Examples
{
    [Message(code = MessageCode.S2C_Response)]
    public class S2C_Response : IResponse
    {
        public int rpcId { get; set; }
        public int error { get; set; }

        public static readonly S2C_Response s2c_Response = new S2C_Response();

        public static S2C_Response GetGlobalResponse(int rpcId = 0, int error = 0)
        {
            s2c_Response.rpcId = rpcId;
            s2c_Response.error = error;
            return s2c_Response;
        }
    }
}