#if Server
using Framework.Core.Game;
using Framework.Network;
using Framework.Pool;
using Framework.EntityComponent;

namespace Examples.Lockstep
{
    [MessageHandler(code = MessageCode.Lockstep.C2S_CreateRoom)]
    public class CreateRoomHandler : RequestHandler<C2S_CreateRoom>
    {
        protected override void Run(Session session, C2S_CreateRoom request)
        {
            IResponse s2c_response;
            var player = session.GetComponent<PlayerComponent>().player;
            var roomsComponent = session.GetEntityParent().GetComponent<RoomsComponent>();
            var room = roomsComponent.OnPlayerCreateRoom(player);
            if (room != null)
            {
                var s2c_CreateRoom = new S2C_CreateRoom()
                {
                    roomData = room.GetRoomData()
                };

                s2c_response = s2c_CreateRoom;
            }
            else
            {
                s2c_response = S2C_Response.s2c_Response;
                s2c_response.error = NetError.ERR_ENTERROOM_FAILED;
            }
            
            s2c_response.rpcId = request.rpcId;
            session.Reply(s2c_response);
            
            if (room != null)
            {
                room.CheckState();
            }
        }
    }

    [MessageHandler(code = MessageCode.Lockstep.C2S_GetRooms)]
    public class GetRoomsHandler : RequestHandler<C2S_GetRooms, S2C_GetRooms>
    {
        protected override void Run(Session session, C2S_GetRooms request, S2C_GetRooms response)
        {
            var roomsComponent = session.GetEntityParent().GetComponent<RoomsComponent>();

            var datas = ListPool<RoomSimpleData>.Get();
            roomsComponent.GetRoomSimpleDatas(datas);

            response.datas = datas;
            session.Reply(response);
            
            ListPool<RoomSimpleData>.Release(datas);
        }
    }

    [MessageHandler(code = MessageCode.Lockstep.C2S_GetRoom)]
    public class GetRoomHandler : RequestHandler<C2S_GetRoom>
    {
        protected override void Run(Session session, C2S_GetRoom request)
        {
            IResponse s2c_response;
            
            var player = session.GetComponent<PlayerComponent>().player;
            var roomsComponent = session.GetEntityParent().GetComponent<RoomsComponent>();
            var room = roomsComponent.FindRoomByPlayerId(player.userID);
            if (room != null)
            {
                var roomComponent = RoomsComponent.GetPlayerRoomComponent(player);
                roomComponent.room = room;
                
                var s2c_getRoom = new S2C_GetRoom();
                s2c_getRoom.roomData = room.GetRoomData();
                if (room.isInGame)
                {
                    var (ip, port) = room.GetIpPort();
                    s2c_getRoom.ip = ip;
                    s2c_getRoom.port = port;
                }

                s2c_response = s2c_getRoom;
            }
            else
            {
                s2c_response = S2C_Response.GetGlobalResponse();
            }

            s2c_response.rpcId = request.rpcId;
            session.Reply(s2c_response);
        }
    }

    [MessageHandler(code = MessageCode.Lockstep.C2S_EnterRoom)]
    public class EnterRoomHandler : RequestHandler<C2S_EnterRoom>
    {
        protected override void Run(Session session, C2S_EnterRoom request)
        {
            IResponse s2c_response;
            var player = session.GetComponent<PlayerComponent>().player;
            var roomsComponent = session.GetEntityParent().GetComponent<RoomsComponent>();
            var room = roomsComponent.OnPlayerEnterRoom(player, request.id);
            if (room != null)
            {
                var s2c_enterRoom = new S2C_EnterRoom
                {
                    roomData = room.GetRoomData(),
                };

                s2c_response = s2c_enterRoom;
            }
            else
            {
                s2c_response = S2C_Response.s2c_Response;
                s2c_response.error = NetError.ERR_ENTERROOM_FAILED;
            }
            
            s2c_response.rpcId = request.rpcId;
            session.Reply(s2c_response);

            if (room != null)
            {
                room.CheckState();
            }
        }
    }
    
    [MessageHandler(code = MessageCode.Lockstep.C2S_LeaveRoom)]
    public class LeaveRoomHandler : RequestHandler<C2S_LeaveRoom, S2C_Response>
    {
        protected override void Run(Session session, C2S_LeaveRoom request, S2C_Response response)
        {
            var player = session.GetComponent<PlayerComponent>().player;
            var roomsComponent = session.GetEntityParent().GetComponent<RoomsComponent>();
            if (!roomsComponent.OnPlayerLeaveRoom(player))
            {
                response.error = NetError.ERR_LEAVEROOM_FAILED;
            }
            
            session.Reply(response);
        }
    }
    
    [MessageHandler(code = MessageCode.Lockstep.C2S_StartGame)]
    public class StartGameHandler : RequestHandler<C2S_StartGame, S2C_Response>
    {
        protected override void Run(Session session, C2S_StartGame request, S2C_Response response)
        {
            session.Reply(response);
            
            var room = (Room) session.GetEntityParent();
            room.EnterGame();
        }
    }

    [MessageHandler(code = MessageCode.Lockstep.C2S_EnterGame)]
    public class EnterGameHandler : RequestHandler<C2S_EnterGame>
    {
        protected override void Run(Session session, C2S_EnterGame request)
        {
            IResponse s2c_response;
            
            var room = (Room) session.GetEntityParent();
            if (room != null && room.isInGame && room.PlayerEnterGame(session, request.userId))
            {
                var s2c_enterGame = new S2C_EnterGame();
                s2c_enterGame.gameData = room.GetGameData();

                s2c_response = s2c_enterGame;
            }
            else
            {
                s2c_response = S2C_Response.s2c_Response;
                s2c_response.error = NetError.ERR_ENTERGAME_FAILED;
            }

            s2c_response.rpcId = request.rpcId;
            session.Reply(s2c_response);
        }
    }

    [MessageHandler(code = MessageCode.Lockstep.C2S_ExitGame)]
    public class ExitGameHandler : RequestHandler<C2S_ExitGame, S2C_ExitGame>
    {
        protected override void Run(Session session, C2S_ExitGame request, S2C_ExitGame response)
        {
            var room = (Room) session.GetEntityParent();
            var userId = session.GetComponent<PlayerIDComponent>().playerID;
            room.world.PlayerLeaveGame(userId);
            session.Reply(response);
        }
    }

    [MessageHandler(code = MessageCode.Lockstep.C_GameLoading)]
    public class GameLoadingHandler : MessageHandler<C_GameLoading>
    {
        protected override void Run(Session session, C_GameLoading message)
        {
            var room = (Room) session.GetEntityParent();
            if (room != null && room.state == RoomState.Game)
            {
                var playerId = session.GetComponent<PlayerIDComponent>().playerID;
                room.world.SetPlayerLoading(playerId, message.value);
            }
        }
    }

    [MessageHandler(code = MessageCode.Lockstep.C_UnitCmd)]
    public class UnitCmdHandler : MessageHandler<C_UnitCmd>
    {
        protected override void Run(Session session, C_UnitCmd request)
        {
            var room = (Room) session.GetEntityParent();
            if (room != null)
            {
                room.world.OnUnitCmd(request.frame, request.cmds);
            }
        }
    }
}
#endif