using UnityEngine;

namespace Platformer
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

        public virtual Quaternion GetRotation()
        {
            return transform.rotation;
        }

        public virtual void SetRotation(Quaternion value)
        {
            transform.rotation = value;
        }

        protected virtual void OnDestroy()
        {
            
        }
    }
}
