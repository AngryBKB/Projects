using Framework.Core.Game;

namespace Examples
{
    
    [Message(code = MessageCode.Lockstep.C2S_Login)]
    public class C2S_LoginLan : IRequest
    {
        public int rpcId { get; set; }
        public string name;
    }
    
    [Message(code = MessageCode.Lockstep.S2C_Login)]
    public class S2C_LoginLan : IResponse
    {
        public int rpcId { get; set; }
        public int error { get; set; }
        public int id;
        public Lockstep.RoomData roomData;
    }
}