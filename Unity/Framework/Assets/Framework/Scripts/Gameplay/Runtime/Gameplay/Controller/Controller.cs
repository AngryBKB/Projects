using UnityEngine;

namespace Framework.Gameplay
{
    [DisallowMultipleComponent]
    public class Controller : MonoBehaviour
    {
        protected Pawn pawn;
        
        public virtual void Possess(Pawn inPawn)
        {
            UnPossess();
            
            if (inPawn == null)
            {
                return;
            }
            
            inPawn.UnPossessController();
            inPawn.PossessedBy(this);
            pawn = inPawn;
        }
    
        public virtual void UnPossess()
        {
            if (pawn != null)
            {
                pawn.UnPossessed();
                pawn = null;
            }
        }
        
        public Pawn GetPawn()
        {
            return pawn;
        }

        public Pawn GetPawn<T>() where T : Pawn
        {
            return (T)pawn;
        }
        
        public virtual Camera GetCamera()
        {
            return null;
        }
        
        protected virtual void OnDestroy()
        {
            
        }
    }
}