using System.Collections.Generic;
using Framework.Core;

namespace Examples.Lockstep
{
    [Message(MessageCode.C2S_EnterRoom)]
    public class C2S_EnterRoom : IRequest
    {
        public int rpcId { get; set; }
    }

    public struct RoomData
    {
        public int frame;
        public int seed;
        public List<FrameCmd> cmds;
    }
    
    [Message(MessageCode.S2C_EnterRoom)]
    public class S2C_EnterRoom : IResponse
    {
        public int rpcId { get; set; }
        public int error { get; set; }
        public RoomData roomData;
    }

    [Message(MessageCode.S_EnterRoom)]
    public class S_EnterRoom : IMessage
    {
        public UnitData unit;
    }

    [Message(MessageCode.C2S_LeaveRoom)]
    public class C2S_LeaveRoom : IRequest
    {
        public int rpcId { get; set; }
    }

    [Message(MessageCode.S_LeaveRoom)]
    public class S_LeaveRoom : IMessage
    {
        public int id;
    }

    public struct UnitCmd
    {
        public LVector2 move;
        public bool sprint;
    }

    public enum RoomCmdType
    {
        None,
        EnterRoom,
        LeaveRoom,
    }
    
    public class RoomCmd
    {
#if Server
        private Player player;
        
        public Player GetPlayer()
        {
            return player;
        }

        public void SetPlayer(Player p)
        {
            player = p;
        }
#endif

        public RoomCmdType type;
        public UnitData unit;
        public int id;
    }

    public struct UnitCmds
    {
        public int id;
        public UnitCmd unitCmd;
    }

    [Message(MessageCode.C_UnitCmd)]
    public class C_UnitCmd : IMessage
    {
        public int frame;
        public UnitCmd cmd;
    }

    public class FrameCmd
    {
        public int frame;
        public List<RoomCmd> roomCmds;
        public List<UnitCmds> unitCmds;

        public void Clear()
        {
            frame = 0;
            roomCmds.Clear();
            unitCmds.Clear();
        }

        public bool HasAnyCmd()
        {
            return roomCmds != null && roomCmds.Count > 0 || unitCmds != null && unitCmds.Count > 0;
        }
    }

    [Message(MessageCode.S_StepRoom)]
    public class S_StepRoom : IMessage
    {
        public FrameCmd cmd;
    }
}