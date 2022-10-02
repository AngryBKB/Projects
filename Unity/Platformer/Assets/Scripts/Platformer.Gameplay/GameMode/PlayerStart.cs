using UnityEngine;

namespace Platformer.Gameplay
{
    public class PlayerStart : MonoBehaviour
    {
        private static PlayerStart[] playerStarts;

        public PlayerID playerID;
        public Vector2 direction;
        
        public Vector3 Position
        {
            get
            {
                return transform.position;
            }
        }

        
        public static void LevelStart()
        {
            playerStarts = FindObjectsOfType<PlayerStart>();
        }

        public static PlayerStart FindPlayerStart(PlayerID id)
        {
            if (playerStarts != null)
            {
                foreach (var playerStart in playerStarts)
                {
                    if (playerStart.enabled && playerStart.playerID == id)
                    {
                        return playerStart;
                    }
                }
            }

            return null;
        }
        
        public static Vector3 FindPosition(PlayerID id)
        {
            if (playerStarts != null)
            {
                foreach (var playerStart in playerStarts)
                {
                    if (playerStart.enabled && playerStart.playerID == id)
                    {
                        return playerStart.Position;
                    }
                }
            }
            
            return Vector3.zero;
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (direction == Vector2.zero)
            {
                return;
            }
            
            var start = transform.position;
            var dir = direction.normalized * 1.5f;
            var arrowLength = dir.magnitude * 0.2f;
            DebugHelper.DrawArrow(start, dir, Color.green, arrowLength);
        }
#endif
    }
}