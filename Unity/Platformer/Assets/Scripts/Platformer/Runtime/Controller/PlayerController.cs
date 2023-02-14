using UnityEngine;

namespace Platformer
{
    [RequireComponent(typeof(PlayerInputComponent))]
    public class PlayerController : Controller
    {
        [SerializeField]
        private PlayerCamera2 playerCameraClass;
    
        protected Transform cachedTransform;
        protected PlayerCamera2 playerCamera;
        protected PlayerInputComponent playerInput;
    
        private bool rotationInputDirty;
        private Quaternion rotationInput;
    
        protected virtual void Awake()
        {
            cachedTransform = transform;
            playerInput = GetComponent<PlayerInputComponent>();
            rotationInput = cachedTransform.rotation;
    
            playerCamera = Instantiate(playerCameraClass);
            playerCamera.SetPlayerController(this);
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
    
        public void SyncRotation()
        {
            if (rotationInputDirty)
            {
                cachedTransform.rotation = rotationInput;
                rotationInputDirty = false;
            }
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
    
        public Quaternion GetRotationInput()
        {
            return rotationInput;
        }
    }
}
