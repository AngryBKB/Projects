using Framework.Core;

namespace Examples.Lockstep
{
#if Server
    [Message(MessageCode.C2S_EnterRoom, MessageAttribute.Type.Handler)]
    public class EnterRoomHandler : RequestHandler<C2S_EnterRoom>
    {
        protected override void Run(Session session, C2S_EnterRoom request)
        {
            var room = session.parent.GetChild<Room>();
            if (room == null)
            {
                room = new Room(session.parent);
            }

            IResponse response;
            var player = session.GetComponent<PlayerComponent>().player;
            if (room.Enter(player))
            {
                var s2c_enterRoom = new S2C_EnterRoom
                {
                    roomData = new RoomData()
                    {
                        frame = room.frame,
                        seed = room.seed,
                        cmds = room.historyCmds,
                    }
                };

                // var units = new List<UnitData>();
                // foreach (var u in room.units)
                // {
                //     units.Add(new UnitData() { id = u.player.userID, name = u.player.userName });
                // }
                
                response = s2c_enterRoom;
            }
            else
            {
                response = new S2C_Response();
                response.error = NetError.ERR_ENTERROOM_FAILED;
            }

            response.rpcId = request.rpcId;
            session.Reply(response);
        }
    }
    
    [Message(MessageCode.C2S_LeaveRoom, MessageAttribute.Type.Handler)]
    public class LeaveRoomHandler : RequestHandler<C2S_LeaveRoom, S2C_Response>
    {
        protected override void Run(Session session, C2S_LeaveRoom request, S2C_Response response)
        {
            var room = session.parent.GetChild<Room>();
            if (room != null)
            {
                room.Leave(session.GetComponent<PlayerComponent>().player);
            }

            session.Reply(response);
        }
    }

    [Message(MessageCode.C_UnitCmd, MessageAttribute.Type.Handler)]
    public class UnitCmdHandler : MessageHandler<C_UnitCmd>
    {
        protected override void Run(Session session, C_UnitCmd request)
        {
            var room = session.parent.GetChild<Room>();
            if (room != null)
            {
                var id = session.GetComponent<PlayerComponent>().player.userID;
                room.OnUnitCmd(id, request.frame, request.cmd);
            }
        }
    }
#else
    [Message(MessageCode.S_EnterRoom, MessageAttribute.Type.Handler)]
    public class EnterRoomHandler : MessageHandler<S_EnterRoom>
    {
        protected override void Run(Session session, S_EnterRoom message)
        {
            var room = Player.current.GetChild<Room>();
            if (room != null)
            {
                room.UnitEnter(message.unit);
            }
        }
    }
    
    [Message(MessageCode.S_LeaveRoom, MessageAttribute.Type.Handler)]
    public class LeaveRoomHandler : MessageHandler<S_LeaveRoom>
    {
        protected override void Run(Session session, S_LeaveRoom message)
        {
            var room = Player.current.GetChild<Room>();
            if (room != null)
            {
                room.UnitLeave(message.id);
            }
        }
    }
    
    [Message(MessageCode.S_StepRoom, MessageAttribute.Type.Handler)]
    public class StepRoomHandler : MessageHandler<S_StepRoom>
    {
        protected override void Run(Session session, S_StepRoom message)
        {
            var room = Player.current.GetChild<Room>();
            if (room != null)
            {
                room.Step(message.cmd);
            }
        }
    }
#endif
}