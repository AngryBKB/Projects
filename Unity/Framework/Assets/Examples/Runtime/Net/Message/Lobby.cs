using System.Collections.Generic;
using Framework.Core.Game;

namespace Examples.StateSync
{
    [Message(MessageCode.C2S_EnterLobby)]
    public class C2S_EnterLobby : IRequest
    {
        public int rpcId { get; set; }
    }

    [Message(MessageCode.S2C_EnterLobby)]
    public class S2C_EnterLobby : IResponse
    {
        public int rpcId { get; set; }
        public int error { get; set; }

        public List<UnitInfo> units;
    }

    [Message(MessageCode.S_EnterLobby)]
    public class S_EnterLobby : IMessage
    {
        public UnitInfo unit;
    }
    
    [Message(MessageCode.C2S_LeaveLobby)]
    public class C2S_LeaveLobby : IRequest
    {
        public int rpcId { get; set; }
    }

    [Message(MessageCode.S_LeaveLobby)]
    public class S_LeaveLobby : IMessage
    {
        public int id;
    }

    public struct UnitState
    {
        public int id;
        public LVector3 pos;
    }
    
    [Message(MessageCode.S_UnitState)]
    public class S_UnitState : IMessage
    {
        public List<UnitState> states;
    }
    
    [Message(MessageCode.C_UnitCommand)]
    public class C_UnitCommand : IMessage
    {
        public ReqCommand command;
    }

    public struct ReqCommand
    {
        public int sequence;
        public LVector2 move;
        public bool sprint;
    }

    [Message(MessageCode.S_UnitCommand)]
    public class S_UnitCommand : IMessage
    {
        public List<AckCommand> commands;
    }

    public struct AckCommand
    {
        public int sequence;
        public LVector3 position;
    }
}