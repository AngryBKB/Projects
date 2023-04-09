using UnityEngine;

namespace Platformer
{
    public class Pawn : Actor
    {
        [SerializeField]
        protected AIController aiControllerClass;

        [SerializeField]
        protected AIPossessMethod aiPossessMethod;

        [SerializeField]
        protected CameraTarget cameraTargetClass;
    
        protected Controller controller;
        protected PlayerState playerState;
        protected Vector3 prevInputVector;
        protected Vector3 inputVector;
        protected CameraTarget cameraTarget;

        protected virtual void Awake()
        {
            cameraTarget = GameHelper.Instantiate(cameraTargetClass);
            cameraTarget.SetFollow(GetFollow());

            if (aiPossessMethod == AIPossessMethod.Spawned)
            {
                var aiController = GameHelper.Instantiate(aiControllerClass);
                aiController.Possess(this);
            }
        }

        protected virtual void Start()
        {
            
        }
    
        public virtual void PossessedBy(Controller newController)
        {
            controller = newController;
            if (controller is PlayerController playerController)
            {
                playerState = playerController.GetPlayerState();
            }
        }
    
        public virtual void UnPossessed()
        {
            controller = null;
            playerState = null;
        }
    
        public virtual void UnPossessController()
        {
            if (controller != null)
            {
                controller.UnPossess();
            }
        }
    
        public virtual Movement GetMovement()
        {
            return null;
        }
        
        public Controller GetController()
        {
            return controller;
        }

        public PlayerState GetPlayerState()
        {
            return playerState;
        }
    
        public PlayerID GetPlayerID()
        {
            if (controller is PlayerController playerController)
            {
                return playerController.GetPlayerID();
            }

            return PlayerID.None;
        }
    
        public void SetPositionAndDirection(Vector3 position, Vector3 direction)
        {
            var up = transform.up;
            direction = Vector3.ProjectOnPlane(direction, up);
            var rotation = Quaternion.LookRotation(direction, up);
            transform.SetPositionAndRotation(position, rotation);
        }
    
        public void SetMovementInput(Vector3 value)
        {
            inputVector = value;
        }

        public void SetMovementInput(float x, float y, float z)
        {
            inputVector.Set(x, y, z);
        }
        
        public void SetMovementInput(Vector3 direction, float scale)
        {
            inputVector = direction * scale;
        }
    
        public void AddMovementInput(Vector3 value)
        {
            inputVector += value;
        }
    
        public void AddMovementInput(Vector3 direction, float scale)
        {
            inputVector += direction * scale;
        }
    
        public Vector3 GetPendingMovementInputVector()
        {
            return inputVector;
        }
    
        public Vector3 GetPrevMovementInputVector()
        {
            return prevInputVector;
        }
        
        public Vector3 ConsumeMovementInputVector()
        {
            prevInputVector = inputVector;
            inputVector = Vector3.zero;
            return prevInputVector;
        }
    
        public Quaternion GetControllerRotation()
        {
            return controller.GetRotation();
        }
        
        public virtual Transform GetFollow()
        {
            return null;
        }

        public virtual CameraTarget GetCameraTarget()
        {
            return cameraTarget;
        }
    }
}
