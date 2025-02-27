namespace Framework.Netcode
{
    public struct NetworkTime
    {
        public float time { get; private set; }
        public int tickRate { get; private set; }
        public float tickInterval { get; private set; }
        public int tick { get; private set; }
        public float timeOffset { get; private set; }

        public float fixedTime
        {
            get
            {
                return tick * tickInterval;
            }
        }

        public NetworkTime(int tickRate)
        {
            this.tickRate = tickRate;
            tickInterval = 1f / tickRate;
            time = 0;
            timeOffset = 0;
            tick = 0;
        }

        public NetworkTime(int tickRate, int tick) : this(tickRate)
        {
            this.tick = tick;
            time = tick * tickInterval;
        }
        
        public NetworkTime(int tickRate, float timeSec) : this(tickRate)
        {
            time = timeSec;
            UpdateCache();
        }

        private void UpdateCache()
        {
            tick = (int)(time / tickInterval);
        }

        public NetworkTime TimeTicksAgo(int ticks)
        {
            return new NetworkTime(tickRate, time - ticks * tickInterval);
        }
    }
}