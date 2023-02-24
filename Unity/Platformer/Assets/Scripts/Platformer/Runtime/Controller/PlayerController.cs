using UnityEngine;

namespace Platformer
{
    [RequireComponent(typeof(PlayerInputComponent))]
    public class PlayerController : Controller
    {
        [SerializeField]
        private GameCamera gameCameraClass;
    
        protected Transform cachedTransform;
        protected GameCamera gameCamera;
        protected PlayerInputComponent playerInput;
    
        private bool rotationInputDirty;
        private Quaternion rotationInput;
    
        protected virtual void Awake()
        {
            cachedTransform = transform;
            playerInput = GetComponent<PlayerInputComponent>();
            rotationInput = cachedTransform.rotation;

            if (gameCameraClass != null)
            {
                gameCamera = Instantiate(gameCameraClass);
            }

            OnGameCameraChange(null);
            var cameraBrain = GameMode.Get().GetCameraBrain();
            cameraBrain.onCameraBlendStartEvent += OnCameraBlendStart;
            cameraBrain.onCameraBlendCompleteEvent += OnCameraBlendComplete;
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

        private void OnCameraBlendStart(ICamera from, ICamera to)
        {
            var fromCamera = from as GameCamera;
            if (fromCamera != null)
            {
                fromCamera.SetOwner(this);
            }
            
            var toCamera = to as GameCamera;
            if (toCamera != null)
            {
                toCamera.SetOwner(this);
            }
        }

        private void OnCameraBlendComplete(ICamera from, ICamera to)
        {
            var fromCamera = from as GameCamera;
            if (fromCamera != null && fromCamera.GetOwner() == this)
            {
                fromCamera.SetOwner(null);
            }
            
            var toCamera = to as GameCamera;
            if (toCamera != null)
            {
                if (gameCamera == toCamera)
                {
                    return;
                }

                var prevGameCamera = gameCamera;
                gameCamera = toCamera;
                OnGameCameraChange(prevGameCamera);
            }
        }

        protected virtual void OnGameCameraChange(GameCamera prevGameCamera)
        {
            if (prevGameCamera != null)
            {
                prevGameCamera.SetOwner(null);
            }
            
            if (gameCamera != null)
            {
                gameCamera.SetOwner(this);
            }
        }
    
        public void SyncRotation()
        {
            if (rotationInputDirty)
            {
                cachedTransform.rotation = rotationInput;
                rotationInputDirty = false;
            }
        }

        public override Quaternion GetRotation()
        {
            return rotationInput;
        }

        public override void SetRotation(Quaternion rotation)
        {
            rotationInput = rotation;
            rotationInputDirty = true;
        }
        
        public virtual void AddRotationInput(Quaternion rotation)
        {
            rotationInput = rotation * rotationInput;
            rotationInputDirty = true;
        }
    
        public virtual void AddYawInput(float angle, Space space = Space.Self)
        {
            AddYawInput(Vector3.up, angle, space);
        }
    
        public virtual void AddYawInput(Vector3 direction, float angle, Space space = Space.Self)
        {
            if (space == Space.Self)
            {
                direction = rotationInput * direction;
            }
    
            rotationInput = Quaternion.AngleAxis(angle, direction) * rotationInput;
            rotationInputDirty = true;
        }
    
        public virtual void AddPitchInput(float angle, Space space = Space.Self)
        {
            AddPitchInput(Vector3.right, angle, space);
        }
        
        public virtual void AddPitchInput(Vector3 direction, float angle, Space space = Space.Self)
        {
            if (space == Space.Self)
            {
                direction = rotationInput * direction;
            }
    
            rotationInput = Quaternion.AngleAxis(angle, direction) * rotationInput;
            rotationInputDirty = true;
        }
    
        public virtual void AddRollInput(float angle, Space space = Space.Self)
        {
            AddRollInput(Vector3.forward, angle, space);
        }
    
        public virtual void AddRollInput(Vector3 direction, float angle, Space space = Space.Self)
        {
            if (space == Space.Self)
            {
                direction = rotationInput * direction;
            }
    
            rotationInput = Quaternion.AngleAxis(angle, direction) * rotationInput;
            rotationInputDirty = true;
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
                    cameraBrain.onCameraBlendCompleteEvent -= OnCameraBlendComplete;
                }
            }
        }
    }
}
