using System;
using System.Collections.Generic;
using Examples.Lockstep;
using Framework.Core.Game;
using Framework.Network;
using Framework.ECS;

namespace Examples
{
    public class PlayersComponent : ComponentBase
    {
        private readonly Dictionary<long, Player> players = new Dictionary<long, Player>();

        public void AddPlayer(Session session, PlayerData playerData)
        {
            var player = new Player(session.GetEntityParent());
            player.Parse(playerData);
            
            player.session.SetSession(session as ISession);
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
                var roomsComponent = session.GetEntityParent().GetComponent<RoomsComponent>();
                roomsComponent.OnPlayerLeaveRoom(player);
  
                Destroy(player);
            }
        }

        public void SendToAll(IMessage message)
        {
            foreach (var player in players.Values)
            {
                player.session.Send(message);
            }
        }

        public void CloseAll()
        {
            foreach (var player in players.Values)
            {
                player.session.Close();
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