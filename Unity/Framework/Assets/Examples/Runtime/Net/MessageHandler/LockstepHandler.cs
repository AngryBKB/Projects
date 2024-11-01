using Framework.Core;
using Framework.Pool;

namespace Examples.Lockstep
{
#if Server
    [MessageHandler(MessageCode.Lockstep.C2S_CreateRoom)]
    public class CreateRoomHandler : RequestHandler<C2S_CreateRoom>
    {
        protected override void Run(Session session, C2S_CreateRoom request)
        {
            IResponse response;
            var player = session.GetComponent<PlayerComponent>().player;
            var roomComponent = RoomsComponent.GetPlayerRoomComponent(player);
            if (roomComponent.room == null)
            {
                var roomsComponent = session.parent.GetComponent<RoomsComponent>();
                var room = roomsComponent.CreateRoom();

                room.AddPlayer(player);
                roomComponent.room = room;
                    
                var s2c_CreateRoom = new S2C_CreateRoom()
                {
                    roomData = new RoomData()
                    {
                        id = room.id,
                        playerDatas = room.GetPlayerData(),
                    }
                };

                response = s2c_CreateRoom;
            }
            else
            {
                response = S2C_Response.s2c_Response;
                response.rpcId = request.rpcId;
                response.error = NetError.ERR_ENTERROOM_FAILED;
            }

            response.rpcId = request.rpcId;
            session.Reply(response);
            
            if (roomComponent.room != null)
            {
                roomComponent.room.CheckState();
            }
        }
    }

    [MessageHandler(MessageCode.Lockstep.C2S_GetRooms)]
    public class GetRoomsHandler : RequestHandler<C2S_GetRooms, S2C_GetRooms>
    {
        protected override void Run(Session session, C2S_GetRooms request, S2C_GetRooms response)
        {
            var roomsComponent = session.parent.GetComponent<RoomsComponent>();

            var datas = ListPool<RoomSimpleData>.Get();
            roomsComponent.GetRoomSimpleDatas(datas);

            response.datas = datas;
            session.Reply(response);
            
            ListPool<RoomSimpleData>.Release(datas);
        }
    }

    [MessageHandler(MessageCode.Lockstep.C2S_EnterRoom)]
    public class EnterRoomHandler : RequestHandler<C2S_EnterRoom>
    {
        protected override void Run(Session session, C2S_EnterRoom request)
        {
            IResponse response;
            var player = session.GetComponent<PlayerComponent>().player;
            var roomComponent = RoomsComponent.GetPlayerRoomComponent(player);
            if (roomComponent.room == null)
            {
                var roomsComponent = session.parent.GetComponent<RoomsComponent>();
                var room = roomsComponent.FindRoom(request.id);

                if (room != null)
                {
                    room.AddPlayer(player);
                    roomComponent.room = room;
                
                    var s2c_enterRoom = new S2C_EnterRoom
                    {
                        roomData = new RoomData()
                        {
                            id = room.id,
                            playerDatas = room.GetPlayerData(),
                        }
                    };

                    response = s2c_enterRoom;
                }
                else
                {
                    response = S2C_Response.GetGlobalResponse(request.rpcId, NetError.ERR_ENTERROOM_FAILED);
                }
            }
            else
            {
                response = S2C_Response.GetGlobalResponse(request.rpcId, NetError.ERR_ENTERROOM_FAILED);
            }

            response.rpcId = request.rpcId;
            session.Reply(response);

            if (roomComponent.room != null)
            {
                roomComponent.room.CheckState();
            }
        }
    }
    
    [MessageHandler(MessageCode.Lockstep.C2S_LeaveRoom)]
    public class LeaveRoomHandler : RequestHandler<C2S_LeaveRoom, S2C_Response>
    {
        protected override void Run(Session session, C2S_LeaveRoom request, S2C_Response response)
        {
            var player = session.GetComponent<PlayerComponent>().player;
            var roomComponent = RoomsComponent.GetPlayerRoomComponent(player);
            if (roomComponent != null)
            {
                var room = roomComponent.room;
                if (room != null)
                {
                    roomComponent.room = null;
                    var valid = room.RemovePlayer(player);
                    if (valid)
                    {
                        if (!room.hasPlayer)
                        {
                            var roomsComponent = session.parent.GetComponent<RoomsComponent>();
                            roomsComponent.RemoveRoom(room.id);
                        }
                    }
                    else
                    {
                        response.error = NetError.ERR_LEAVEROOM_FAILED;
                    }
                }
            }

            session.Reply(response);
        }
    }

    [MessageHandler(MessageCode.Lockstep.C2S_EnterGame)]
    public class EnterGameHandler : RequestHandler<C2S_EnterGame>
    {
        protected override void Run(Session session, C2S_EnterGame request)
        {
            IResponse response;
            
            var room = (Room) session.parent;
            if (room != null && room.isInGame)
            {
                if (room.PlayerEnterGame(session, request.userId))
                {
                    var s2c_enterGame = new S2C_EnterGame();
                    s2c_enterGame.rpcId = request.rpcId;
                    s2c_enterGame.gameData = room.GetGameData();

                    response = s2c_enterGame;
                }
                else
                {
                    response = S2C_Response.GetGlobalResponse(request.rpcId, NetError.ERR_ENTERGAME_FAILED);
                }
            }
            else
            {
                response = S2C_Response.GetGlobalResponse(request.rpcId, NetError.ERR_ENTERGAME_FAILED);
            }

            session.Reply(response);
        }
    }

    [MessageHandler(MessageCode.Lockstep.C2S_ExitGame)]
    public class ExitGameHandler : RequestHandler<C2S_ExitGame, S2C_ExitGame>
    {
        protected override void Run(Session session, C2S_ExitGame request, S2C_ExitGame response)
        {
            var room = (Room) session.parent;
            var userId = session.GetComponent<PlayerIDComponent>().playerID;
            room.world.PlayerLeaveGame(userId);
            session.Reply(response);
        }
    }

    [MessageHandler(MessageCode.Lockstep.C_GameLoading)]
    public class GameLoadingHandler : MessageHandler<C_GameLoading>
    {
        protected override void Run(Session session, C_GameLoading message)
        {
            var room = (Room) session.parent;
            if (room != null && room.state == RoomState.Game)
            {
                var playerId = session.GetComponent<PlayerIDComponent>().playerID;
                room.world.SetPlayerLoading(playerId, message.value);
            }
        }
    }

    [MessageHandler(MessageCode.Lockstep.C_UnitCmd)]
    public class UnitCmdHandler : MessageHandler<C_UnitCmd>
    {
        protected override void Run(Session session, C_UnitCmd request)
        {
            var room = (Room) session.parent;
            if (room != null)
            {
                room.world.OnUnitCmd(request.frame, request.cmds);
            }
        }
    }
#else
    [MessageHandler(MessageCode.Lockstep.S_EnterRoom)]
    public class EnterRoomHandler : MessageHandler<S_EnterRoom>
    {
        protected override void Run(Session session, S_EnterRoom message)
        {
            RoomManager.Instance.OnPlayerEnter(message.data);
        }
    }

    [MessageHandler(MessageCode.Lockstep.S_LeaveRoom)]
    public class LeaveRoomHandler : MessageHandler<S_LeaveRoom>
    {
        protected override void Run(Session session, S_LeaveRoom message)
        {
            RoomManager.Instance.OnPlayerLeave(message.id);
        }
    }

    [MessageHandler(MessageCode.Lockstep.S_EnterGame)]
    public class EnterGameHandler : MessageHandler<S_EnterGame>
    {
        protected override void Run(Session session, S_EnterGame message)
        {
            LockstepManager.instance.Connect(message.ip, message.port);
        }
    }

    [MessageHandler(MessageCode.Lockstep.S_GameLoadings)]
    public class GameLoadingsHandler : MessageHandler<S_GameLoadings>
    {
        protected override void Run(Session session, S_GameLoadings message)
        {
            LockstepManager.instance.world.OnGameLoadings(message.values);
        }
    }

    [MessageHandler(MessageCode.Lockstep.S_StartGame)]
    public class StartGameHandler : MessageHandler<S_StartGame>
    {
        protected override void Run(Session session, S_StartGame message)
        {
            LockstepManager.instance.Start();
        }
    }

    [MessageHandler(MessageCode.Lockstep.S_TickGame)]
    public class TickGameHandler : MessageHandler<S_TickGame>
    {
        protected override void Run(Session session, S_TickGame message)
        {
            LockstepManager.instance.Tick(message.cmd);
        }
    }
#endif
}