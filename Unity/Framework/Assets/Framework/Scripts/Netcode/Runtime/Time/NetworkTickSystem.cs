using System;

namespace Framework.Netcode
{
    public class NetworkTickSystem
    {
        internal int tickRate;
        public NetworkTime serverTime { get; internal set; }

        public event Action onTick;

        public NetworkTickSystem(int tickRate, float time)
        {
            this.tickRate = tickRate;
            serverTime = new NetworkTime(tickRate, time);
        }

        public void Reset(float time)
        {
            serverTime = new NetworkTime(tickRate, time);
        }
        
        public void Update(float time)
        {
            var lastTick = serverTime.tick;

            var cachedTime = new NetworkTime(tickRate, time);
            var curTick = cachedTime.tick;
            
            for (var i = lastTick + 1; i <= curTick; i++)
            {
                serverTime = new NetworkTime(tickRate, i);
                onTick?.Invoke();
            }

            serverTime = cachedTime;
        }
    }
}