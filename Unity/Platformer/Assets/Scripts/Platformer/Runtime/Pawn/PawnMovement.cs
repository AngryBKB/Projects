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
            pawn.onPhysicsVolumeChangedEvent += OnPhysicsVolumeChanged;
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
                pawn.onPhysicsVolumeChangedEvent -= OnPhysicsVolumeChanged;
            }
            
            base.OnDestroy();
        }
    }
}
