using UnityEngine;

namespace Platformer
{
    [RequireComponent(typeof(PlayerInputComponent))]
    public class PlayerController : Controller
    {
        [SerializeField]
        private CameraBase cameraBaseClass;

        protected CameraBase cameraBase;
        protected PlayerInputComponent playerInput;
    
        protected virtual void Awake()
        {
            playerInput = GetComponent<PlayerInputComponent>();
            
            if (cameraBaseClass != null)
            {
                cameraBase = GameHelper.Instantiate(cameraBaseClass);
            }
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
    }
}
