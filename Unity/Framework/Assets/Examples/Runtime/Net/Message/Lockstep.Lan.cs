using Framework.Core.Game;

namespace Examples.Lockstep
{
    [Message(code = MessageCode.Lockstep.S_Login)]
    public class S_Login : IMessage
    {
        public RoomPlayerData data;
    }
    
    [Message(code = MessageCode.Lockstep.S_EnterGameLan)]
    public class S_EnterGameLan : IMessage
    {
        public GameData gameData;
    }
}