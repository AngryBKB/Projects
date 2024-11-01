using System;

#if !Server
using UnityEngine;
#endif

namespace Examples
{
    public class FixedUpdate
    {
        private int frameRate;
        private float updateDeltaTime;
        private double lastUpdateTime;

        public event Action<float> onTick;

        public FixedUpdate(int frameRate)
        {
            SetFrameRate(frameRate);
            lastUpdateTime = Time.time;
        }

        public FixedUpdate(float deltaTime)
        {
            updateDeltaTime = deltaTime;
            lastUpdateTime = Time.time;
        }
        
        public void Update()
        {
            if (updateDeltaTime <= 0)
            {
                lastUpdateTime = Time.time;
                return;
            }
            
            var deltaTime = Time.time - lastUpdateTime;
            var count = (int)(deltaTime / updateDeltaTime);
            if (onTick != null)
            {
                for (var i = 0; i < count; i++)
                {
                    onTick.Invoke(updateDeltaTime);
                }
            }

            lastUpdateTime += updateDeltaTime * count;
        }

        public void SetFrameRate(int rate)
        {
            frameRate = rate;
            if (rate > 0)
            {
                updateDeltaTime = 1f / frameRate;
            }
            else
            {
                updateDeltaTime = 0;
            }
        }

        public void SetDeltaTime(float time, bool resetTimer = false)
        {
            updateDeltaTime = time;
            if (resetTimer)
            {
                lastUpdateTime = Time.time;
            }
        }
    }
}