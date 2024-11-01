using System;
using System.Collections.Generic;
using Examples.Lockstep;
using Framework.Core;
using Framework.ECS;

namespace Examples
{
    public class PlayersComponent : ComponentBase
    {
        private readonly Dictionary<long, Player> players = new Dictionary<long, Player>();

        public void AddPlayer(Session session, PlayerData playerData)
        {
            var player = new Player(session.parent);
            player.Parse(playerData);
            
            player.GetComponent<SessionComponent>().SetSession(session);
            session.AddComponent<PlayerComponent>().player = player;
            
            players.Add(session.channelId, player);
        }

        public Player FindPlayer(int userId)
        {
            foreach (var player in players.Values)
            {
                if (player.userID == userId)
                {
                    return player;
                }
            }
            
            return null;
        }

        public void RemovePlayer(Session session)
        {
            if (players.TryGetValue(session.channelId, out var player))
            {
                players.Remove(session.channelId);
                var roomComponent = player.GetComponent<RoomComponent>();
                if (roomComponent != null)
                {
                    var room = roomComponent.room;
                    if (room != null)
                    {
                        room.RemovePlayer(player);
                        if (!room.hasPlayer)
                        {
                            var roomsComponent = session.parent.GetComponent<RoomsComponent>();
                            roomsComponent.RemoveRoom(room.id);
                        }
                    }
                }
                
                Destroy(player);
            }
        }

        public void Foreach(Action<Player> action)
        {
            foreach (var player in players.Values)
            {
                action(player);
            }
        }
    }
}