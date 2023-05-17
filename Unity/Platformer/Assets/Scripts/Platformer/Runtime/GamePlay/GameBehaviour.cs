using UnityEngine;

namespace Platformer
{
    public class GameBehaviour : MonoBehaviour
    {
        protected Controller owner;

        public void SetOwner(Controller value)
        {
            var prevOwner = owner;
            owner = value;
            OnOwnerChange(prevOwner);
        }

        public Controller GetOwner()
        {
            return owner;
        }

        public PlayerState GetPlayerState()
        {
            if (owner != null)
            {
                return owner.GetPlayerState();
            }

            return null;
        }
        
        protected virtual void OnOwnerChange(Controller prevOwner)
        {
            
        }
    }
}