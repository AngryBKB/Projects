using Framework.Core.Game;

namespace Examples.Lockstep
{
    [Message(MessageCode.Lockstep.S_Login)]
    public class S_Login : IMessage
    {
        public RoomPlayerData data;
    }
    
    [Message(MessageCode.Lockstep.S_Quit)]
    public class S_Quit : IMessage
    {
        public int playerId;
    }

    [Message(MessageCode.Lockstep.C2S_Quit)]
    public class C2S_Quit : IRequest
    {
        public int rpcId
        {
            get;
            set;
        }
    }
    
    [Message(MessageCode.Lockstep.S2C_Quit)]
    public class S2C_Quit : IResponse
    {
        public int rpcId
        {
            get;
            set;
        }

        public int error
        {
            get;
            set;
        }
    }
    
    [Message(MessageCode.Lockstep.S_EnterGameLan)]
    public class S_EnterGameLan : IMessage
    {
        public GameData gameData;
    }
}