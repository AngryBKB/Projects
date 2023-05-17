using UnityEngine;

namespace Platformer.Example
{
    public class Bouncer : Volume
    {
        [SerializeField]
        private Vector3 launchImpulse = new Vector3(0, 10, 0);

        [SerializeField]
        private bool overrideVerticalVelocity = true;

        [SerializeField]
        private bool overrideLateralVelocity;

        [SerializeField]
        private bool forceNoGround = true;
        
        protected override void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out Character character))
            {
                character.Launch(launchImpulse, overrideVerticalVelocity, overrideLateralVelocity, forceNoGround);
            }
        }
        
#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            Quaternion rotation;
            if (Math.IsZero(launchImpulse))
            {
                rotation = Quaternion.identity;
            }
            else
            {
                rotation = Quaternion.LookRotation(launchImpulse);
            }

            UnityEditor.Handles.ArrowHandleCap(0, transform.position, rotation, 1, UnityEngine.EventType.Repaint);
        }
#endif
    }
}