using UnityEngine;

namespace Platformer
{
    public class GameMode : MonoBehaviour
    {
        [SerializeField]
        private PlayerController playerControllerClass;
    
        [SerializeField]
        private Pawn pawnClass;

        private CameraBrain cameraBrain;

        private static GameMode instance;

        public static GameMode Instance
        {
            get
            {
                return instance;
            }
        }
    
        protected virtual void Awake()
        {
            instance = this;
            cameraBrain = FindObjectOfType<CameraBrain>();
            PlayerStart.LevelStart();
        }
    
        protected virtual void Start()
        {
            var controller = Instantiate(playerControllerClass);
    
            var pawn = Instantiate(pawnClass);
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

        public CameraBrain GetCameraBrain()
        {
            return cameraBrain;
        }
    }
}
