using Framework.Core.Game;

namespace Examples
{
    [Message(code = MessageCode.C2S_Login)]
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

    [Message(code = MessageCode.S2C_Login)]
    public class S2C_Login : IResponse
    {
        public int rpcId { get; set; }
        public int error { get; set; }
        public double time;
        public PlayerData player;
    }
    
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

    [Message(code = MessageCode.S_Kicked)]
    public class S_Kicked : IMessage
    {
        
    }
}