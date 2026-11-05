using System.Collections.Generic;
using Framework.Core.Game;

namespace Examples.Lockstep
{
    [Message(code = MessageCode.Lockstep.C2S_EnterRoom)]
    public class C2S_EnterRoom : IRequest
    {
        public int rpcId { get; set; }
        public int id;
    }
    
    [Message(code = MessageCode.Lockstep.S2C_EnterRoom)]
    public class S2C_EnterRoom : IResponse
    {
        public int rpcId { get; set; }
        public int error { get; set; }
        public RoomData roomData;
    }

    public struct RoomData
    {
        public int id;
        public int homeowner;
        public List<RoomPlayerData> playerDatas;
    }

    public struct RoomPlayerData
    {
        public int id;
        public string name;
    }

    [Message(code = MessageCode.Lockstep.C2S_CreateRoom)]
    public class C2S_CreateRoom : IRequest
    {
        public int rpcId
        {
            get;
            set;
        }
    }

    [Message(code = MessageCode.Lockstep.S2C_CreateRoom)]
    public class S2C_CreateRoom : IResponse
    {
        public int rpcId { get; set; }
        public int error { get; set; }
        public RoomData roomData;
    }
    
    [Message(code = MessageCode.Lockstep.C2S_GetRooms)]
    public class C2S_GetRooms : IRequest
    {
        public int rpcId
        {
            get;
            set;
        }
    }

    [Message(code = MessageCode.Lockstep.S2C_GetRooms)]
    public class S2C_GetRooms : IResponse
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

        public List<RoomSimpleData> datas;
    }

    [Message(code = MessageCode.Lockstep.C2S_GetRoom)]
    public class C2S_GetRoom : IRequest
    {
        public int rpcId
        {
            get;
            set;
        }
    }

    [Message(code = MessageCode.Lockstep.S2C_GetRoom)]
    public class S2C_GetRoom : IResponse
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

        public RoomData roomData;
        public string ip;
        public int port;
    }

    public struct RoomSimpleData
    {
        public int id;
        public int playerNum;
        public int maxPlayerNum;
    }

    public struct RoomLocalSimpleData
    {
        public int id;
        public int playerNum;
        public int maxPlayerNum;
        public int port;
    }

    [Message(code = MessageCode.Lockstep.S_EnterRoom)]
    public class S_EnterRoom : IMessage
    {
        public RoomPlayerData data;
    }

    [Message(code = MessageCode.Lockstep.C2S_LeaveRoom)]
    public class C2S_LeaveRoom : IRequest
    {
        public int rpcId { get; set; }
    }
    
    [Message(code = MessageCode.Lockstep.S_LeaveRoom)]
    public class S_LeaveRoom : IMessage
    {
        public int id;
    }

    [Message(code = MessageCode.Lockstep.S_SetHomeowner)]
    public class S_SetHomeowner : IMessage
    {
        public int id;
    }

    public struct UnitCmds
    {
        public int id;
        public List<CommandJson> commands;
    }
    
    public struct CommandJson
    {
        public ushort code;
        public string json;
    }

    [Message(code = MessageCode.Lockstep.C_UnitCmd)]
    public class C_UnitCmd : IMessage
    {
        public int frame;
        public UnitCmds cmds;
    }

    public class FrameCmd
    {
        public int frame;
        public List<UnitCmds> unitCmds;

        public void Clear()
        {
            frame = 0;
            if (unitCmds != null)
            {
                unitCmds.Clear();
            }
        }

        public bool HasAnyCmd()
        {
            return unitCmds != null && unitCmds.Count > 0;
        }
    }

    [Message(code = MessageCode.Lockstep.C2S_StartGame)]
    public class C2S_StartGame : IRequest
    {
        public int rpcId
        {
            get;
            set;
        }
    }
    
    [Message(code = MessageCode.Lockstep.S_EnterGame)]
    public class S_EnterGame : IMessage
    {
        public string ip;
        public int port;
    }

    [Message(code = MessageCode.Lockstep.C2S_EnterGame)]
    public class C2S_EnterGame : IRequest
    {
        public int rpcId
        {
            get;
            set;
        }

        public int userId;
    }

    [Message(code = MessageCode.Lockstep.S2C_EnterGame)]
    public class S2C_EnterGame : IResponse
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
        
        public GameData gameData;
    }

    public class GameData
    {
        public int frame;
        public LFloat deltaTime;
        public int seed;
        public List<GamePlayerData> playerDatas;
        public List<FrameCmd> cmds;
    }

    public struct GamePlayerData
    {
        public int id;
        public string name;
        public int pos;
        public float loadingPercent;
    }

    [Message(code = MessageCode.Lockstep.C2S_ExitGame)]
    public class C2S_ExitGame : IRequest
    {
        public int rpcId
        {
            get;
            set;
        }
        
        public static readonly C2S_ExitGame empty = new C2S_ExitGame();
    }

    [Message(code = MessageCode.Lockstep.S2C_ExitGame)]
    public class S2C_ExitGame : IResponse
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

    [Message(code = MessageCode.Lockstep.C_GameLoading)]
    public class C_GameLoading : IMessage
    {
        public float value;
        
        public static readonly C_GameLoading empty = new C_GameLoading();
    }
    
    [Message(code = MessageCode.Lockstep.S_GameLoadings)]
    public class S_GameLoadings : IMessage
    {
        public List<PlayerLoadingData> datas;
    }

    public struct PlayerLoadingData
    {
        public int userID;
        public float percent;

        public PlayerLoadingData(int userID, float percent)
        {
            this.userID = userID;
            this.percent = percent;
        }
    }

    [Message(code = MessageCode.Lockstep.S_StartGame)]
    public class S_StartGame : IMessage
    {
        
    }

    [Message(code = MessageCode.Lockstep.S_StepGame)]
    public class S_StepGame : IMessage
    {
        public FrameCmd cmd;
    }

    [Message(code = MessageCode.Lockstep.S_RoomSnapshot)]
    public class S_RoomSnapshot : IMessage
    {
        public bool inRoom;
        public RoomData roomData;
        public bool inGame;
        public string ip;
        public int port;
    }
}