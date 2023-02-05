using UnityEngine;

namespace Platformer
{
    public class Pawn : Actor
    {
        [SerializeField]
        protected PlayerID playerID;
    
        [SerializeField]
        private AIController aiControllerClass;
    
        protected Controller controller;
        protected Vector3 prevInputVector;
        protected Vector3 inputVector;
    
        public virtual void PossessedBy(Controller newController)
        {
            controller = newController;
        }
    
        public virtual void UnPossessed()
        {
            controller = null;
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
        
        public Controller GetController(bool createAIController = true)
        {
            if (controller == null && createAIController)
            {
                AIController aiController;
                if (aiControllerClass != null)
                {
                    aiController = Instantiate(aiControllerClass).GetComponent<AIController>();
                }
                else
                {
                    var go = new GameObject(nameof(AIController));
                    aiController = go.AddComponent<AIController>();
                }
                
                aiController.Possess(this);
            }
    
            return controller;
        }
    
        public PlayerID GetPlayerID()
        {
            return playerID;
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
        
        public void SetMovementInput(Vector3 direction, float scaleValue)
        {
            inputVector = direction * scaleValue;
        }
    
        public void AddMovementInput(Vector3 value)
        {
            inputVector += value;
        }
    
        public void AddMovementInput(Vector3 direction, float scaleValue)
        {
            inputVector += direction * scaleValue;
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
            var playerController = GetController(false) as PlayerController;
            if (playerController != null)
            {
                return playerController.GetRotationInput();
            }
            
            return Quaternion.identity;
        }
    }
}
