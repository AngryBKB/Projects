using UnityEngine;

namespace Framework.Gameplay
{
    public class Pawn : Actor
    {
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
        
        public virtual Transform GetFollow()
        {
            return transform;
        }
        
        public Controller GetController()
        {
            return controller;
        }
        
        protected virtual void OnDestroy()
        {
            UnPossessController();
        }
    }
}