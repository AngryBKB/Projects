using System.Collections.Generic;
using Framework.Core;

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
    
    [Message(MessageCode.Lockstep.C_GameLoadingLan)]
    public class C_GameLoadingLan : IMessage
    {
        public float value;
        
        public static readonly C_GameLoadingLan empty = new C_GameLoadingLan();
    }
    
    [Message(MessageCode.Lockstep.S_GameLoadingsLan)]
    public class S_GameLoadingsLan : IMessage
    {
        public List<PlayerLoadingData> datas;
    }
    
    [Message(MessageCode.Lockstep.S_StartGameLan)]
    public class S_StartGameLan : IMessage
    {
        
    }
    
    [Message(MessageCode.Lockstep.S_StepGameLan)]
    public class S_StepGameLan : IMessage
    {
        public FrameCmd cmd;
    }
}