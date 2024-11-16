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

        private float time;
        private void FixedUpdate()
        {
            var nowTime = Time.time;
            LockstepManager.Instance.Tick();
            
            Log.Error("FixedUpdate:{0}, {1}", nowTime, nowTime - time);
            time = nowTime;
        }
    }
}