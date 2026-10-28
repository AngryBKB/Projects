using Framework.Core;
using UnityEngine;

namespace Examples.Lockstep
{
    public class LockstepTicker : MonoSingleton<LockstepTicker>
    {
        [SerializeField, Min(1)]
        private int maxTicksPerFrame = 3;

        [SerializeField, Min(1)]
        private int maxCatchUpTicksPerFrame = 20;

        private float tickInterval = 1f / 30f;
        private float accumulator;
        private bool ticking;

        public float speed { get; private set; } = 1f;

        public void SetDeltaTime(float deltaTime)
        {
            tickInterval = Mathf.Max(0.0001f, deltaTime);
            accumulator = 0f;
        }

        public void StartTicking()
        {
            accumulator = 0f;
            ticking = true;
        }

        public void StopTicking()
        {
            ticking = false;
            accumulator = 0f;
        }

        public void ChangeSpeed()
        {
            speed = Mathf.Approximately(speed, 1f) ? 1.5f
                : Mathf.Approximately(speed, 1.5f) ? 2f
                : 1f;
        }

        private void Update()
        {
            if (!ticking)
            {
                return;
            }

            var manager = LockstepManager.Instance;
            var world = manager.world;
            if (world == null)
            {
                return;
            }

            // 用自己的累加器推进逻辑帧，不再修改 Time.timeScale / Time.fixedDeltaTime。
            accumulator += Time.unscaledDeltaTime * speed;

            var maxAccumulated = tickInterval * maxTicksPerFrame;
            if (accumulator > maxAccumulated)
            {
                accumulator = maxAccumulated;
            }

            var tickCount = 0;
            while (accumulator >= tickInterval && tickCount < maxTicksPerFrame)
            {
                accumulator -= tickInterval;
                //manager.Tick();
                tickCount += 1;
            }

            // 落后服务端时在实时帧之外补帧，但总预算仍然受限。
            var behind = world.serverFrame - world.frame - 1;
            if (behind <= 0)
            {
                return;
            }

            var extra = Mathf.Min(behind, maxCatchUpTicksPerFrame - tickCount);
            for (var i = 0; i < extra; i++)
            {
                //manager.Tick();
            }
        }
    }
}
