using UnityEngine;

namespace Platformer
{
    [RequireComponent(typeof(PlayerInputComponent))]
    public class PlayerController : Controller
    {
        [SerializeField]
        private VirtualCamera virtualCameraClass;

        protected VirtualCamera virtualCamera;
        protected PlayerInputComponent playerInput;
    
        protected virtual void Awake()
        {
            playerInput = GetComponent<PlayerInputComponent>();
            
            if (virtualCameraClass != null)
            {
                virtualCamera = Instantiate(virtualCameraClass);
            }

            OnCameraChange(null);
            var cameraBrain = GameMode.Get().GetCameraBrain();
            cameraBrain.onCameraBlendStartEvent += OnCameraBlendStart;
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
        
        private void OnCameraBlendStart(ICamera outCamera, ICamera inCamera)
        {
            var prevGameCamera = virtualCamera;
            virtualCamera = inCamera as VirtualCamera;
            OnCameraChange(prevGameCamera);
        }

        protected virtual void OnCameraChange(VirtualCamera prevVirtualCamera)
        {
            
        }

        public override Quaternion GetRotation()
        {
            if (virtualCamera != null)
            {
                return virtualCamera.GetRotation();
            }

            return base.GetRotation();
        }

        public VirtualCamera GetCamera()
        {
            return virtualCamera;
        }

        protected virtual void OnDestroy()
        {
            var gameMode = GameMode.Get();
            if (gameMode != null)
            {
                var cameraBrain = gameMode.GetCameraBrain();
                if (cameraBrain != null)
                {
                    cameraBrain.onCameraBlendStartEvent -= OnCameraBlendStart;
                }
            }
        }
    }
}
