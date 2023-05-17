using UnityEngine;

namespace Platformer
{
    public class PlayerStart : MonoBehaviour
    {
        [SerializeField]
        private PlayerID playerID;
        
        [SerializeField]
        private Vector3 direction;
    
        private static PlayerStart[] playerStarts;

        public static void LevelStart()
        {
            playerStarts = FindObjectsOfType<PlayerStart>(true);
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
                        return playerStart.GetPosition();
                    }
                }
            }
    
            return Vector3.zero;
        }

        public static Quaternion FindRotation(PlayerID id)
        {
            if (playerStarts != null)
            {
                foreach (var playerStart in playerStarts)
                {
                    if (playerStart.enabled && playerStart.playerID == id)
                    {
                        return playerStart.GetRotation();
                    }
                }
            }
            
            return Quaternion.identity;
        }
        
        public Vector3 GetPosition()
        {
            return transform.position;
        }

        public Quaternion GetRotation()
        {
            Quaternion rotation;
            if (Math.IsZero(direction))
            {
                rotation = Quaternion.LookRotation(Vector3.forward);
            }
            else
            {
                rotation = Quaternion.LookRotation(direction);
            }

            return rotation;
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            // var start = transform.position;
            // start.y += 0.01f;
            // var dir = Vector3.Normalize(direction) * 1.5f;
            // var arrowLength = Vector3.Magnitude(dir) * 0.2f;
            // DebugHelper.DrawArrow(start, dir, Color.green, arrowLength);

            UnityEditor.Handles.ArrowHandleCap(0, transform.position, GetRotation(), 1, UnityEngine.EventType.Repaint);
        }
#endif
    }
}
