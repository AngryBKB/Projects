using UnityEngine;

namespace Platformer.Gameplay
{
    public abstract class Controller : MonoBehaviour
    {
        protected Pawn pawn;

        protected virtual void Awake()
        {
            
        }

        public virtual void OnPossess(Pawn inPawn)
        {
            pawn = inPawn;
        }
    }
}