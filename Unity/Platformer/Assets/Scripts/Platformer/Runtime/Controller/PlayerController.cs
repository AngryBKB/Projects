using UnityEngine;

namespace Platformer
{
    [RequireComponent(typeof(PlayerInputComponent))]
    public class PlayerController : Controller
    {
        [SerializeField]
        private CameraBase cameraBaseClass;

        protected PlayerID playerID;
        protected CameraBase cameraBase;
        protected PlayerInputComponent playerInput;
    
        protected virtual void Awake()
        {
            playerInput = GetComponent<PlayerInputComponent>();
            cameraBase = GameHelper.Instantiate(cameraBaseClass);
        }

        public void InitPlayerID(PlayerID value)
        {
            playerID = value;
        }

        public void InitPlayerState(PlayerState value)
        {
            playerState = value;
            playerState.SetOwner(this);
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

        public PlayerID GetPlayerID()
        {
            return playerID;
        }
    }
}
