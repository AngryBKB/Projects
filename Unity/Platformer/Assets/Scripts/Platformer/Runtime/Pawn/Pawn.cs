using UnityEngine;

namespace Platformer
{
    public class Pawn : Actor
    {
        [SerializeField]
        private AIController aiControllerClass;

        [SerializeField]
        private AIPossessMethod aiPossessMethod = AIPossessMethod.Disabled;

        [SerializeField]
        private PlayerID autoPossessPlayerID = PlayerID.None;
    
        protected Controller controller;
        protected PlayerState playerState;
        protected Vector3 prevInputVector;
        protected Vector3 inputVector;

        protected override void Awake()
        {
            if (aiPossessMethod == AIPossessMethod.Spawned)
            {
                GameMode.Get().CreateAIController(aiControllerClass, this);
            }
        }

        protected virtual void OnEnable()
        {
            
        }

        public virtual void PossessedBy(Controller newController)
        {
            controller = newController;
            playerState = controller.GetPlayerState();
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

        public bool IsPossessed()
        {
            return controller != null;
        }
    
        public virtual Movement GetMovement()
        {
            return null;
        }

        public virtual void StopMovement()
        {
            var movement = GetMovement();
            if (movement != null)
            {
                movement.StopMovement();
            }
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
            if (controller == null)
            {
                return Quaternion.identity;
            }
            
            return controller.GetRotation();
        }
        
        public virtual Transform GetFollow()
        {
            return transform;
        }

        public PlayerID GetAutoPossessPlayerID()
        {
            return autoPossessPlayerID;
        }

        protected virtual void OnDisable()
        {
  
        }

        protected override void OnDestroy()
        {
            UnPossessController();
            base.OnDestroy();
        }
    }
}
