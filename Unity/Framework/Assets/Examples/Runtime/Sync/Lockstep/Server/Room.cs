// using System.Collections.Generic;
// using Framework.Core;
// using Framework.ECS;
//
// namespace Examples.Lockstep
// {
//     public class Room : Entity
//     {
//         public readonly int id;
//         public RoomState state { get; private set; }
//         
//         public LockstepWorld world { get; private set; }
//         
//         public readonly List<Player> players = new List<Player>();
//
//         public bool isInGame
//         {
//             get
//             {
//                 return state == RoomState.Game;
//             }
//         }
//         
//         public const int MaxPlayer = 1;
//         
//         public int count
//         {
//             get
//             {
//                 return players.Count;
//             }
//         }
//
//         public bool hasPlayer
//         {
//             get
//             {
//                 return count > 0;
//             }
//         }
//
//         public Room(int id, Entity parent) : base(nameof(Room) + id, parent)
//         {
//             this.id = id;
//             state = RoomState.Prepare;
//         }
//
//         public bool AddPlayer(Player player)
//         {
//             if (players.Contains(player) || count >= MaxPlayer)
//             {
//                 return false;
//             }
//
//             if (hasPlayer)
//             {
//                 var s_enterRoom = new S_EnterRoom();
//                 var data = new RoomPlayerData {id = player.userID, name = player.userName};
//                 s_enterRoom.data = data;
//                 
//                 foreach (var p in players)
//                 {
//                     p.session.Send(s_enterRoom);
//                 }
//             }
//             
//             players.Add(player);
//             return true;
//         }
//
//         public void CheckState()
//         {
//             if (count == MaxPlayer)
//             {
//                 EnterGame();
//             }
//         }
//         
//         public void EnterGame()
//         {
//             if (state != RoomState.Prepare)
//             {
//                 return;
//             }
//
//             state = RoomState.Game;
//             world = new LockstepWorld(this);
//             world.SetPlayersFrom(players);
//             world.StartGame();
//
//             var s_EnterGame = new S_EnterGame();
//             s_EnterGame.ip = networkComponent.ip;
//             s_EnterGame.port = networkComponent.port;
//             foreach (var player in players)
//             {
//                 player.session.Send(s_EnterGame);
//             }
//         }
//
//         public bool RemovePlayer(Player player)
//         {
//             if (state == RoomState.Game)
//             {
//                 return false;
//             }
//             
//             if (players.Remove(player))
//             {
//                 if (hasPlayer)
//                 {
//                     var s_leaveRoom = new S_LeaveRoom {id = player.userID};
//                     foreach (var p in players)
//                     {
//                         p.session.Send(s_leaveRoom);
//                     }
//                 }
//             }
//
//             return true;
//         }
//
//         public bool PlayerEnterGame(Session session, int userId)
//         {
//             var player = players.Find(p => p.userID == userId);
//             if (player != null)
//             {
//                 world.PlayerEnterGame(session, userId);
//                 return true;
//             }
//
//             return false;
//         }
//
//         public GameData GetGameData()
//         {
//             return world.GetGameData();
//         }
//
//         public List<RoomPlayerData> GetPlayerData()
//         {
//             var datas = new List<RoomPlayerData>();
//             foreach (var player in players)
//             {
//                 var data = new RoomPlayerData();
//                 data.id = player.userID;
//                 data.name = player.userName;
//
//                 datas.Add(data);
//             }
//
//             return datas;
//         }
//     }
//
//     public enum RoomState
//     {
//         Prepare,
//         Game,
//     }
// }