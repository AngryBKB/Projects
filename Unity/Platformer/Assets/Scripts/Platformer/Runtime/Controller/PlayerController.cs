using UnityEngine;

namespace Platformer
{
    [RequireComponent(typeof(PlayerInputComponent))]
    public class PlayerController : Controller
    {
        [SerializeField]
        private CameraBase cameraBaseClass;

        protected PlayerID playerID;
        protected HUD hud;
        protected CameraBase cameraBase;
        protected PlayerInputComponent playerInput;
    
        protected virtual void Awake()
        {
            playerInput = GetComponent<PlayerInputComponent>();
            hud = GameMode.Get().CreateHUD(this);
            cameraBase = GameHelper.Instantiate(cameraBaseClass);

            GameMode.Get().onPause.AddListener(OnPauseEvent);
        }

        public void InitPlayerID(PlayerID value)
        {
            playerID = value;
        }
    
        protected virtual void Start()
        {
            SetupInputComponent();
        }
    
        protected virtual void Update()
        {
            
        }
    
        protected virtual void SetupInputComponent()
        {
            
        }

        protected virtual void OnPauseEvent(bool pause)
        {
            
        }

        public override Quaternion GetRotation()
        {
            if (cameraBase != null)
            {
                return cameraBase.GetRotation();
            }

            return base.GetRotation();
        }

        public CameraBase GetCameraBase()
        {
            return cameraBase;
        }

        public HUD GetHUD()
        {
            return hud;
        }
        
        public PlayerID GetPlayerID()
        {
            return playerID;
        }

        public PlayerInputComponent GetPlayerInputComponent()
        {
            return playerInput;
        }

        protected override void OnDestroy()
        {
            var gameMode = GameMode.Get();
            if (gameMode != null)
            {
                gameMode.onPause.RemoveListener(OnPauseEvent);
            }

            base.OnDestroy();
        }
    }
}
