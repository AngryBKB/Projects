using Framework.Gameplay;
using UnityEngine;

namespace Examples
{
    [RequireComponent(typeof(Movement))]
    public class MotionSystemComponent : MonoBehaviour
    {
        private readonly MotionActorInfo motionActorInfo = new MotionActorInfo();
        private MotionClip currentMotionClip;
        private bool hasMotionClip;

        private void Awake()
        {
            motionActorInfo.movement = GetComponent<Movement>();
        }

        public void Tick(float deltaTime)
        {
            if (!hasMotionClip)
            {
                return;
            }

            if (currentMotionClip.Tick(motionActorInfo, deltaTime))
            {
                currentMotionClip = null;
                hasMotionClip = false;
            }
        }

        public void PlayMotion(MotionClip motionClip)
        {
            motionActorInfo.Reset();
            currentMotionClip = motionClip;
            hasMotionClip = true;
        }
        
        public bool HasMotion()
        {
            return hasMotionClip;
        }
    }
}