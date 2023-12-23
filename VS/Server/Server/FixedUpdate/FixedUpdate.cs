using System;

namespace Examples
{
    public class FixedUpdate
    {
        private int frameRate;
        private float updateDeltaTime;
        private double lastUpdateTime;

        public event Action<float> actions;

        public FixedUpdate(int frameRate)
        {
            SetFrameRate(frameRate);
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
            if (actions != null)
            {
                for (var i = 0; i < count; i++)
                {
                    actions.Invoke(updateDeltaTime);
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
    }
}