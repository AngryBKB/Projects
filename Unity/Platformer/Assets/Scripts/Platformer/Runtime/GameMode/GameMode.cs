using UnityEngine;

namespace Platformer
{
    public class GameMode : MonoBehaviour
    {
        [SerializeField]
        private PlayerController playerControllerClass;
    
        [SerializeField]
        private Pawn pawnClass;
    
        protected virtual void Awake()
        {
            PlayerStart.LevelStart();
        }
    
        protected virtual void Start()
        {
            var controller = Instantiate(playerControllerClass).GetComponent<PlayerController>();
    
            var pawn = Instantiate(pawnClass).GetComponent<Pawn>();
            controller.Possess(pawn);
            
            var playerStart = PlayerStart.FindPlayerStart(pawn.GetPlayerID());
            if (playerStart)
            {
                pawn.SetPositionAndDirection(playerStart.GetPosition(), playerStart.GetDirection());
            }
            else
            {
                pawn.SetPositionAndDirection(Vector3.zero, Vector3.forward);
            }
        }
    }
}
