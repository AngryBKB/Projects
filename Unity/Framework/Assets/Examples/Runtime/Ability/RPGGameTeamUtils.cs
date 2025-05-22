using System.Collections.Generic;
using Framework.Gameplay;
using UnityEngine;

namespace Examples
{
    public static class RPGGameTeamUtils
    {
        public static void FindActorInRadius(uint team, Vector3 position, float radius, TeamAttitude attitude, List<Actor> actors)
        {
            RPGGameUtils.FindActorInRadius(position, radius, actors);
            for (var i = actors.Count; i >= 0; i--)
            {
                var actor = actors[i];
                if (GenericTeamUtils.GetTeamAttitudeTowards(team, actor) != attitude)
                {
                    actors.RemoveAt(i);
                }
            }
        }
    }
}