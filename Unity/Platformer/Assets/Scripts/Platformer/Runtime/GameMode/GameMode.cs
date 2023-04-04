using UnityEngine;

namespace Platformer
{
    [DefaultExecutionOrder(-10)]
    [DisallowMultipleComponent]
    public class GameMode : MonoBehaviour
    {
        [SerializeField]
        protected PlayerController playerControllerClass;
    
        [SerializeField]
        protected Pawn pawnClass;

        protected static GameMode instance;
        protected PlayerController playerController;
        protected CameraBrain cameraBrain;

        private int frame;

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

        private void Update()
        {
            frame += 1;
        }

        protected virtual void Start()
        {
            playerController = GameHelper.Instantiate(playerControllerClass);
    
            var pawn = GameHelper.Instantiate(pawnClass);
            playerController.Possess(pawn);
            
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

        public PlayerController GetFirstPlayerController()
        {
            return playerController;
        }

        public int GetFrame()
        {
            return frame;
        }
    }
}
