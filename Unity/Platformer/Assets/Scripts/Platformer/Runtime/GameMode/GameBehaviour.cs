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

        protected virtual void OnOwnerChange(Controller prevOwner)
        {
            
        }

        public virtual Quaternion GetControllerRotation()
        {
            if (owner != null)
            {
                return owner.GetRotation();
            }
            
            return Quaternion.identity;
        }
    }
}