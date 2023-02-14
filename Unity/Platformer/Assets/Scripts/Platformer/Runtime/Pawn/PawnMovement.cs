using UnityEngine;

namespace Platformer
{
    public class PawnMovement : Movement
    {
        protected Pawn pawn;
    
        protected override void Awake()
        {
            base.Awake();
            pawn = GetComponent<Pawn>();
            pawn.OnPhysicsVolumeChangedEvent += OnPhysicsVolumeChanged;
        }
    
        public PhysicsVolume GetPhysicsVolume()
        {
            return pawn.GetPhysicsVolume();
        }
        
        public Vector3 GetPendingInputVector()
        {
            return pawn.GetPendingMovementInputVector();
        }
    
        public Vector3 GetPrevInputVector()
        {
            return pawn.GetPrevMovementInputVector();
        }
    
        public Vector3 ConsumeInputVector()
        {
            return pawn.ConsumeMovementInputVector();
        }
    
        public Vector3 GetPendingInputVector(Vector3 normal, float scale, float clamp = 1)
        {
            var inputVector = pawn.GetPendingMovementInputVector();
            var projectInputVector = Vector3.Normalize(Vector3.ProjectOnPlane(inputVector, normal));
            return projectInputVector * (scale * Mathf.Clamp(inputVector.magnitude, 0, clamp));
        }
        
        public Vector3 GetPendingInputVector(float scale, float clamp = 1)
        {
            var inputVector = pawn.GetPendingMovementInputVector();
            return Vector3.Normalize(inputVector) * (scale * Mathf.Clamp(inputVector.magnitude, 0, clamp));
        }
    
        public Quaternion GetControllerRotation()
        {
            return pawn.GetControllerRotation();
        }
        
        protected bool IsInWater()
        {
            var physicsVolume = GetPhysicsVolume();
            return physicsVolume != null && physicsVolume.GetWaterVolume();
        }
        
        protected virtual void OnPhysicsVolumeChanged(PhysicsVolume prevPhysicsVolume)
        {
            
        }
        
        protected override void OnDestroy()
        {
            if (pawn != null)
            {
                pawn.OnPhysicsVolumeChangedEvent -= OnPhysicsVolumeChanged;
            }
            
            base.OnDestroy();
        }
    }
}
