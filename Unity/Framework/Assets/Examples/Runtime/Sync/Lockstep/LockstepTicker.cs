using Framework.Core;
using Framework.Logger;
using UnityEngine;

namespace Examples.Lockstep
{
    public class LockstepTicker : MonoSingleton<LockstepTicker>
    {
        public void SetDeltaTime(float deltaTime)
        {
            Time.fixedDeltaTime = deltaTime;
        }

        public void SetTimeScale(float timeScale)
        {
            Time.timeScale = timeScale;
        }

        private void FixedUpdate()
        {
            LockstepManager.Instance.Tick();
        }
    }
}