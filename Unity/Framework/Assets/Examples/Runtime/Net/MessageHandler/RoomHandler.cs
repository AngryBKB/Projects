using System.Collections.Generic;
using Framework.Core;

namespace Examples
{
#if Server
    [Message(MessageCode.C2S_EnterRoom, MessageAttribute.Type.Handler)]
    public partial class EnterRoomHandler : RequestHandler<C2S_EnterRoom>
    {
        protected override void Run(Session session, C2S_EnterRoom request)
        {
            var room = session.parent.GetChild<Room>();
            if (room == null)
            {
                room = Room.Create();
                room.SetParent(session.parent);
            }

            IResponse response;
            var player = session.GetComponent<PlayerComponent>().player;
            if (room.Enter(player, out var unit))
            {
                var s2c_enterRoom = new S2C_EnterRoom
                {
                    roomData = new RoomData()
                    {
                        tick = room.tick
                    }
                };

                var units = new List<UnitData>
                {
                    new UnitData()
                    {
                        id = unit.player.userID, name = unit.player.userName, tranform = new TranformData()
                        {
                            position = unit.position,
                            rotation = unit.rotation
                        }
                    }
                };

                foreach (var u in room.units)
                {
                    if (u == unit)
                    {
                        continue;
                    }
                    
                    units.Add(new UnitData() { id = u.player.userID, name = u.player.userName, tranform = new TranformData()
                    {
                        position = u.position,
                        rotation = u.rotation
                    }});
                }

                s2c_enterRoom.roomData.units = units;
                response = s2c_enterRoom;
            }
            else
            {
                response = new S2C_OK();
                response.rpcId = request.rpcId;
                response.error = NetError.ERR_ENTERROOM_FAILED;
            }

            response.rpcId = request.rpcId;
            session.Reply(response);
        }
    }
    
    [Message(MessageCode.C2S_LeaveRoom, MessageAttribute.Type.Handler)]
    public partial class LeaveRoomHandler : RequestHandler<C2S_LeaveRoom, S2C_OK>
    {
        protected override void Run(Session session, C2S_LeaveRoom request, S2C_OK response)
        {
            var room = session.parent.GetChild<Room>();
            if (room != null)
            {
                room.Leave(session.GetComponent<PlayerComponent>().player);
            }

            session.Reply(response);
        }
    }
#else
    [Message(MessageCode.S_EnterRoom, MessageAttribute.Type.Handler)]
    public partial class EnterRoomHandler : MessageHandler<S_EnterRoom>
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
    public partial class LeaveRoomHandler : MessageHandler<S_LeaveRoom>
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
#endif
}