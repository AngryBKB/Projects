namespace Framework.Network
{
    public sealed class SilenceTimer
    {
        public float TimeoutSeconds;
        public float MaxSliceSeconds;

        private float silence;

        public SilenceTimer(float timeoutSeconds, float maxSliceSeconds)
        {
            TimeoutSeconds = timeoutSeconds;
            MaxSliceSeconds = maxSliceSeconds;
        }

        public bool Tick(float deltaTime)
        {
            if (deltaTime < 0f)
            {
                deltaTime = 0f;
            }
            else if (MaxSliceSeconds > 0f && deltaTime > MaxSliceSeconds)
            {
                deltaTime = MaxSliceSeconds;
            }

            silence += deltaTime;
            return TimeoutSeconds > 0f && silence >= TimeoutSeconds;
        }

        public void Notify()
        {
            silence = 0f;
        }
    }
}
