
using System;
using Framework.Logger;
using UnityEngine;

namespace Examples.Lockstep
{
    public class LockstepTicker
    {
        public int maxTicksPerFrame = 3;
        public int maxCatchUpTicksPerFrame = 20;

        private float tickInterval = 1f / 30f;
        private float accumulator;
        private bool ticking;

        public float speed { get; private set; } = 1f;
        public event Action onTick;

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

        public void ResetTime()
        {
            accumulator = 0;
        }

        public void ChangeSpeed()
        {
            if (Mathf.Approximately(speed, 1f))
            {
                speed = 1.5f;
            }
            else if (Mathf.Approximately(speed, 1.5f))
            {
                speed = 2f;
            }
            else
            {
                speed = 1f;
            }
        }

        public void Update(float deltaTime, int desiredTickCount = 0)
        {
            if (!ticking)
            {
                return;
            }

            accumulator += deltaTime * speed;

            var maxAccumulated = tickInterval * maxTicksPerFrame;
            if (accumulator > maxAccumulated)
            {
                accumulator = maxAccumulated;
            }

            var tickCount = 0;
            while (accumulator >= tickInterval && tickCount < maxTicksPerFrame)
            {
                accumulator -= tickInterval;
                Tick();
                tickCount += 1;
            }

            if (desiredTickCount <= 0)
            {
                return;
            }

            var extra = Mathf.Min(desiredTickCount, maxCatchUpTicksPerFrame - tickCount);
            for (var i = 0; i < extra; i++)
            {
                Tick();
            }
        }

        private void Tick()
        {
            try
            {
                if (onTick != null)
                {
                    onTick();
                }
            }
            catch (Exception e)
            {
                Log.Exception(e);
            }
        }
    }
}