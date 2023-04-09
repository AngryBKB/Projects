using UnityEngine;

namespace Platformer.Example
{
    public class FlipPlatformManager : Volume
    {
        private FlipPlatform[] flipPlatforms;

        protected override void Start()
        {
            base.Start();
            flipPlatforms = GetComponentsInChildren<FlipPlatform>();
        }
        
        public void OnJump()
        {
            foreach (var flipPlatform in flipPlatforms)
            {
                flipPlatform.OnJump();
            }
        }

        private void FixedUpdate()
        {
            var deltaTime = Time.deltaTime;
            foreach (var flipPlatform in flipPlatforms)
            {
                flipPlatform.OnUpdate(deltaTime);
            }
        }

        protected override void OnTriggerEnter(Collider other)
        {
            base.OnTriggerEnter(other);
            if (other.TryGetComponent(out Character character))
            {
                character.GetOnJumpEvent().AddListener(OnJump);
            }
        }

        protected override void OnTriggerExit(Collider other)
        {
            base.OnTriggerExit(other);
            if (other.TryGetComponent(out Character character))
            {
                character.GetOnJumpEvent().RemoveListener(OnJump);
            }
        }
    }
}