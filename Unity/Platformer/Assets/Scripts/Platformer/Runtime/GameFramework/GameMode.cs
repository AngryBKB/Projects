using System.Collections.Generic;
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

        [SerializeField]
        protected GameState gameStateClass;

        [SerializeField]
        protected PlayerState playerStateClass;

        protected static GameMode instance;
        protected GameState gameState;
        protected readonly List<PlayerController> playerControllers = new List<PlayerController>();
        protected CameraBrain cameraBrain;
        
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
            gameState = GameHelper.Instantiate(gameStateClass);
            CreatePlayerController();
        }

        public PlayerController CreatePlayerController()
        {
            var playerController = GameHelper.Instantiate(playerControllerClass);
            var playerID = (PlayerID)playerControllers.Count;
            playerController.InitPlayerID(playerID);

            var playerState = GameHelper.Instantiate(playerStateClass);
            playerController.InitPlayerState(playerState);

            var pawns = FindObjectsOfType<Pawn>(false);
            Pawn pawn = null;
            foreach (var p in pawns)
            {
                if (p.GetAutoPossessPlayerID() == playerID && !p.IsPossessed())
                {
                    pawn = p;
                    break;
                }
            }

            if (pawn == null)
            {
                pawn = GameHelper.Instantiate(pawnClass);
            }
            
            playerController.Possess(pawn);
            
            var playerStart = PlayerStart.FindPlayerStart(playerID);
            if (playerStart != null)
            {
                var position = playerStart.GetPosition();
                var rotation = playerStart.GetRotation();
                playerController.SetPositionAndRotation(position, rotation);
                pawn.SetPositionAndRotation(position, rotation);
            }

            playerControllers.Add(playerController);
            return playerController;
        }

        public GameState GetGameState()
        {
            return gameState;
        }

        public CameraBrain GetCameraBrain()
        {
            return cameraBrain;
        }

        public PlayerController GetFirstPlayerController()
        {
            return playerControllers[0];
        }

        public PlayerController GetPlayerController(int index)
        {
            if (index >= 0 && index < playerControllers.Count)
            {
                return playerControllers[index];
            }

            return null;
        }
    }
}
