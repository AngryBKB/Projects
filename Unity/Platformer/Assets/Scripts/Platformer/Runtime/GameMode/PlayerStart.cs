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
                        return playerStart.GetPosition();
                    }
                }
            }
    
            return Vector3.zero;
        }
        
        public Vector3 GetPosition()
        {
            return transform.position;
        }
        
        public Vector3 GetDirection()
        {
            return direction;
        }
    
    #if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (direction.sqrMagnitude == 0)
            {
                return;
            }
    
            var start = transform.position + new Vector3(0, 0.01f, 0);
            var dir = direction.normalized * 1.5f;
            var arrowLength = dir.magnitude * 0.2f;
            DebugHelper.DrawArrow(start, dir, Color.green, arrowLength);
        }
    #endif
    }
}
