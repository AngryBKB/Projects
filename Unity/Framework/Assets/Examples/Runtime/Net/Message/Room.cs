using System.Collections.Generic;
using Framework.Core;

namespace Examples
{
    [Message(MessageCode.C2S_EnterRoom)]
    public class C2S_EnterRoom : IRequest
    {
        public int rpcId { get; set; }
    }

    public struct RoomData
    {
        public int tick;
        public List<UnitData> units;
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
}