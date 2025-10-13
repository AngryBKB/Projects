using UnityEngine;

namespace Platformer
{
    [RequireComponent(typeof(PlayerInputComponent))]
    public class PlayerController : Controller
    {
        [SerializeField]
        private CameraBrainBase cameraBrainBaseClass;
    
        [SerializeField]
        private CameraBase cameraBaseClass;

        [SerializeField]
        private CameraTarget cameraTargetClass;

        protected PlayerID playerID;
        protected HUD hud;
        protected CameraBrainBase cameraBrain;
        protected CameraBase cameraBase;
        protected CameraTarget cameraTarget;
        protected PlayerInputComponent playerInput;
    
        protected virtual void Awake()
        {
            playerInput = GetComponent<PlayerInputComponent>();
            hud = GameMode.Get().CreateHUD(this);
            cameraBrain = GameHelper.Instantiate(cameraBrainBaseClass);
            cameraBrain.SetOwner(this);
            cameraBase = GameHelper.Instantiate(cameraBaseClass);
            cameraTarget = GameHelper.Instantiate(cameraTargetClass);
            cameraBase.SetCameraTarget(cameraTarget);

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

        public override void Possess(Pawn inPawn)
        {
            base.Possess(inPawn);
            if (inPawn != null)
            {
                cameraTarget.SetFollow(inPawn.GetFollow());
            }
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

        public override Camera GetCamera()
        {
            if (cameraBrain != null)
            {
                return cameraBrain.GetCamera();
            }

            return null;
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

        public void EnableInput()
        {
            playerInput.Enable();
        }

        public void DisableInput()
        {
            playerInput.Disable();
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
