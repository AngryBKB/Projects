namespace Framework.Netcode
{
    public struct MovingAverage
    {
        private readonly float alpha;
        public float value;
        private bool initialized;
        
        public MovingAverage(int n, float value)
        {
            alpha = 2f / (n + 1);
            initialized = false;
            this.value = value;
        }

        public void AddValue(float newValue)
        {
            if (initialized)
            {
                var delta = newValue - value;
                value += alpha * delta;
            }
            else
            {
                value = newValue;
                initialized = true;
            }
        }

        public void Reset()
        {
            value = 0;
            initialized = false;
        }
    }
}