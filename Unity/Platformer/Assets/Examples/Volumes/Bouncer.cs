using UnityEngine;

namespace Platformer.Examples
{
    public class Bouncer : Volume
    {
        [SerializeField]
        private Vector3 launchImpulse = new Vector3(0, 10, 0);

        [SerializeField]
        private bool overrideVerticalVelocity = true;

        [SerializeField]
        private bool overrideLateralVelocity = true;

        [SerializeField]
        private bool forceNoGround = true;
        
        protected override void OnTriggerEnter(Collider other)
        {
            base.OnTriggerEnter(other);
            var character = other.GetComponent<Character>();
            if (character != null)
            {
                character.Launch(launchImpulse, overrideVerticalVelocity, overrideLateralVelocity, forceNoGround);
            }
        }
    }
}