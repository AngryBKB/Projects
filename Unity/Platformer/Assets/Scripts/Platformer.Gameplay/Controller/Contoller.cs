using UnityEngine;

namespace Platformer.Gameplay
{
    public abstract class Controller : MonoBehaviour
    {
        protected Pawn pawn;

        protected virtual void Awake()
        {
            
        }

        protected virtual void Start()
        {
            
        }

        public virtual void OnPossess(Pawn inPawn)
        {
            pawn = inPawn;
        }
    }
}