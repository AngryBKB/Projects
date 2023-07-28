using System.Collections.Generic;
using UnityEngine;

namespace Platformer
{
    [DefaultExecutionOrder(-10)]
    [DisallowMultipleComponent]
    public partial class GameMode : MonoBehaviour
    {
        [SerializeField]
        protected PlayerController playerControllerClass;
    
        [SerializeField]
        protected Pawn pawnClass;

        [SerializeField]
        protected GameState gameStateClass;

        [SerializeField]
        protected PlayerState playerStateClass;
        
        [SerializeField]
        private HUD hudClass;

        [Space]
        public PauseEvent onPause = new PauseEvent();

        protected static GameMode instance;
        protected GameState gameState;
        protected readonly List<PlayerController> playerControllers = new List<PlayerController>();
        protected CameraBrain cameraBrain;
        protected UISystem uiSystem;
        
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
            else if (instance != this)
            {
                Destroy(gameObject);
            }
        }

        protected virtual void Start()
        {
            gameState = GameHelper.Instantiate(gameStateClass);
            CreatePlayerController();
            UnPause();
        }

        public PlayerController CreatePlayerController()
        {
            var playerController = GameHelper.Instantiate(playerControllerClass);
            var playerID = (PlayerID)playerControllers.Count;
            playerController.InitPlayerID(playerID);

            var playerState = CreatePlayerState();
            playerController.InitPlayerState(playerState);

            Pawn pawn = null;
            var pawns = FindObjectsOfType<Pawn>(false);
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

        public void CreateAIController(AIController controllerClass, Pawn pawn)
        {
            var aiController = GameHelper.Instantiate(controllerClass);
            if (aiController.GetIsWantsPlayerState())
            {
                var ps = CreatePlayerState();
                aiController.InitPlayerState(ps);
            }
                
            aiController.Possess(pawn);
        }

        public PlayerState CreatePlayerState()
        {
            return GameHelper.Instantiate(playerStateClass);
        }

        public HUD CreateHUD(PlayerController playerController)
        {
            var hud = GameHelper.Instantiate(hudClass);
            hud.SetOwner(playerController);
            return hud;
        }

        public void Pause()
        {
            if (Time.timeScale == 0)
            {
                return;
            }
            
            Time.timeScale = 0;
            onPause?.Invoke(true);
        }

        public void UnPause()
        {
            if (Time.timeScale != 0)
            {
                return;
            }
            
            Time.timeScale = 1;
            onPause?.Invoke(false);
        }

        public virtual void OnLevelEnd(Controller controller, LevelEnd levelEnd)
        {
            Pause();
            LoadSceneAsync(levelEnd.GetScene());
        }

        public void LoadScene(string scene)
        {
            GameInstance.Get().LoadScene(scene);
        }

        public void LoadSceneAsync(string scene)
        {
            GameInstance.Get().LoadSceneAsync(scene);
        }
        
        public bool GetIsPause()
        {
            return Time.timeScale == 0;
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
            if (playerControllers.Count > 0)
            {
                return playerControllers[0];
            }
            
            return null;
        }

        public PlayerController GetPlayerController(int index)
        {
            if (index >= 0 && index < playerControllers.Count)
            {
                return playerControllers[index];
            }

            return null;
        }

        public UISystem GetUISystem()
        {
            CreateUISystem();
            return uiSystem;
        }

        protected virtual void CreateUISystem()
        {
            if (uiSystem == null)
            {
                var prefab = Resources.Load<GameObject>(nameof(UISystem));
                if (prefab != null)
                {
                    var go = Instantiate(prefab);
                    uiSystem = go.GetComponent<UISystem>();
                }
            }
        }
    }
}
