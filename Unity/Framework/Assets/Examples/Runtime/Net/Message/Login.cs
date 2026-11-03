using Framework.Core.Game;

namespace Examples
{
    [Message(code = MessageCode.C2S_Login)]
    public class C2S_Login : IRequest
    {
        public int rpcId { get; set; }
        public string account;
        public string password;
        public string token;
    }

    [Message(code = MessageCode.S2C_Login)]
    public class S2C_Login : IResponse
    {
        public int rpcId { get; set; }
        public int error { get; set; }
        public string token;
        public string reconnectToken;
        public double time;
        public long timeZoneFromTicks;
        public PlayerData player;
    }

    [Message(code = MessageCode.C2S_Reconnect)]
    public class C2S_Reconnect : IRequest
    {
        public int rpcId { get; set; }
        public string reconnectToken;
    }

    [Message(code = MessageCode.S2C_Reconnect)]
    public class S2C_Reconnect : IResponse
    {
        public int rpcId { get; set; }
        public int error { get; set; }
        public string reconnectToken;
        public double time;
        public long timeZoneFromTicks;
        public PlayerData player;
        public int generation;
    }

    [Message(code = MessageCode.C2S_Rename)]
    public class C2S_Rename : IRequest
    {
        public int rpcId
        {
            get;
            set;
        }

        public string name;
    }

    [Message(code = MessageCode.S_Kicked)]
    public class S_Kicked : IMessage
    {
        
    }
}