using Framework.Core;
using UnityEngine;

namespace Examples.Lockstep
{
    public class LockstepTicker : MonoSingleton<LockstepTicker>
    {
        public void Init()
        {
        }

        public void SetDeltaTime(float deltaTime)
        {
            Time.fixedDeltaTime = deltaTime;
        }

        public void SetSpeed(float speed)
        {
            speed = Mathf.Clamp(speed, 0.1f, 15);
            Time.timeScale = speed;
        }

        public void ChangeSpeed()
        {
            var timeScale = Time.timeScale;
            if (Mathf.Approximately(timeScale, 1))
            {
                Time.timeScale = 1.5f;
            }
            else if (Mathf.Approximately(timeScale, 1.5f))
            {
                Time.timeScale = 2f;
            }
            // else if (Mathf.Approximately(timeScale, 2f))
            // {
            //     Time.timeScale = 1f;
            // }
            else
            {
                Time.timeScale = 1f;
            }
        }

        private void FixedUpdate()
        {
            if (!LockstepManager.Instance.isInChasingFrame)
            {
                var world = LockstepManager.Instance.world;
                var delta = world.serverFrame - world.frame - 1;
                SetSpeed(1 + delta * 0.1f);
            }

            LockstepManager.Instance.Tick();
        }
    }
}