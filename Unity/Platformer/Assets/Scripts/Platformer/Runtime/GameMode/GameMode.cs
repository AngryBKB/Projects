using UnityEngine;

namespace Platformer
{
    [DefaultExecutionOrder(-10)]
    [DisallowMultipleComponent]
    public class GameMode : MonoBehaviour
    {
        [SerializeField]
        private PlayerController playerControllerClass;
    
        [SerializeField]
        private Pawn pawnClass;

        private CameraBrain cameraBrain;

        private static GameMode instance;

        public static GameMode Get()
        {
            return instance;
        }

        protected virtual void Awake()
        {
            if (instance == null)
            {
                instance = this;
                cameraBrain = FindObjectOfType<CameraBrain>();
                PlayerStart.LevelStart();
            }
            else
            {
                Destroy(gameObject);
            }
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
