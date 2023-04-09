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
            var sqrMag = Vector3.SqrMagnitude(launchImpulse);
            if (Math.IsZero(sqrMag))
            {
                return;
            }

            var direction = launchImpulse / sqrMag;
            DebugHelper.DrawArrow(transform.position, direction, Color.green, 1);
        }
#endif
    }
}