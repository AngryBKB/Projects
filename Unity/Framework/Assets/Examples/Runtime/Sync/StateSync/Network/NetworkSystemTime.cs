using System;

namespace Examples.StateSync
{
    public class NetworkSystemTime
    {
        private float serverTimeSec;
        private float desiredServerTimeOffset;
        private float currentServerTimeOffset;

        public float serverTime
        {
            get
            {
                return serverTimeSec + currentServerTimeOffset;
            }
        }

        public void Tick(float deltaTime)
        {
            serverTimeSec += deltaTime;
            
            var dif = desiredServerTimeOffset - currentServerTimeOffset;
            var difAbs = Math.Abs(dif);
            if (difAbs > 0)
            {
                if (difAbs > 0.2f)
                {
                    serverTimeSec += desiredServerTimeOffset;
                    desiredServerTimeOffset = 0;
                    currentServerTimeOffset = 0;
                }
                else
                {
                    var deltaDif = deltaTime * 0.01f;
                    if (deltaDif >= difAbs)
                    {
                        currentServerTimeOffset = desiredServerTimeOffset;
                    }
                    else
                    {
                        currentServerTimeOffset += deltaDif * Math.Sign(dif);
                    }
                }
            }
        }

        public void SyncTime(float time)
        {
            desiredServerTimeOffset = time - serverTimeSec;
        }
    }
}