using UnityEngine;

namespace Platformer
{
    public class CharacterRootMotion : MonoBehaviour
    {
        [SerializeField]
        private Animator animator;

        [SerializeField]
        private bool useRootMotion;

        private Vector3 deltaPosition;
        private Quaternion deltaRotation;

        private void OnAnimatorMove()
        {
            deltaPosition = animator.deltaPosition;
            deltaRotation = animator.deltaRotation;
        }

        public bool GetUseRootMotion()
        {
            return useRootMotion;
        }

        public void SetUseRootMotion(bool value)
        {
            useRootMotion = value;
        }

        public Vector3 GetDeltaPosition()
        {
            if (useRootMotion)
            {
                return deltaPosition;
            }
            
            return Vector3.zero;
        }

        public Quaternion GetDeltaRotation()
        {
            if (useRootMotion)
            {
                return deltaRotation;
            }
            
            return Quaternion.identity;
        }
    }
}