namespace Framework.Core.Game
{
    public readonly struct TimerWheelLevel
    {
        public readonly int slotCount;
        public readonly int tickInterval;
        
        public TimerWheelLevel(int slotCount, int tickInterval)
        {
            this.slotCount = slotCount;
            this.tickInterval = tickInterval;
        }
    }
}