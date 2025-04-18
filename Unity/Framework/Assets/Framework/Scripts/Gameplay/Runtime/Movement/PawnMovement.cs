using UnityEngine;

namespace Framework.Gameplay
{
    public class PawnMovement : Movement
    {
        protected Pawn pawn;

        protected override void Awake()
        {
            base.Awake();
            pawn = GetComponent<Pawn>();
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
    }
}