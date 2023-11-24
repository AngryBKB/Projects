using UnityEngine;

namespace Platformer
{
    [DisallowMultipleComponent]
    public class Controller : MonoBehaviour
    {
        protected Pawn pawn;
        protected PlayerState playerState;
        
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
        
        public void InitPlayerState(PlayerState value)
        {
            playerState = value;
            playerState.SetOwner(this);
        }
    
        public Pawn GetPawn()
        {
            return pawn;
        }

        public virtual Camera GetCamera()
        {
            return null;
        }
        
        public PlayerState GetPlayerState()
        {
            return playerState;
        }

        public virtual Vector3 GetPosition()
        {
            return transform.position;
        }

        public virtual void SetPosition(Vector3 value)
        {
            transform.position = value;
        }

        public virtual Quaternion GetRotation()
        {
            return transform.rotation;
        }

        public virtual void SetRotation(Quaternion value)
        {
            transform.rotation = value;
        }

        public virtual void SetPositionAndRotation(Vector3 position, Quaternion rotation)
        {
            transform.SetPositionAndRotation(position, rotation);
        }

        protected virtual void OnDestroy()
        {
            
        }
    }
}
