using System;
using System.Collections.Generic;
using Framework.Core;

namespace Examples
{
    public static class Players
    {
        private static readonly Dictionary<long, Player> players = new Dictionary<long, Player>();

        public static void AddPlayer(Player player, Session session)
        {
            players.Add(session.id, player);
        }

        public static void RemovePlayer(Session session)
        {
            players.Remove(session.id);
        }

        public static Player GetPlayer(Session session)
        {
            players.TryGetValue(session.id, out var player);
            return player;
        }

        public static void Foreach(Action<Player> action)
        {
            foreach (var player in players.Values)
            {
                action(player);
            }
        }
    }
}