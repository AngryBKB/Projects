using System;

namespace Framework.Netcode
{
    public class NetworkTimeSystem
    {
        private NetworkManager networkManager;
        public NetworkTickSystem tickSystem { get; private set; }
        private float serverTimeSec;
        private float desiredServerTimeOffset;
        private float currentServerTimeOffset;

        private float serverBufferSec;
        private float hardResetThresholdSec;
        private float adjustmentRatio;
        internal int timeSyncFrequencyTicks;
        
        private const float TimeSyncFrequency = 1f;
        public const float PingInterval = 2;
        public const float DefaultPingValue = 0.15f;
        private const float DefaultServerBufferSec = 0.05f;
        private const float DefaultHardResetThresholdSec = 0.2f;
        private const float DefaultAdjustmentRatio = 0.01f;
        
        public NetworkTimeSystem(float serverBufferSec = DefaultServerBufferSec, float hardResetThresholdSec = DefaultHardResetThresholdSec, float adjustmentRatio = DefaultAdjustmentRatio)
        {
            this.serverBufferSec = serverBufferSec;
            this.hardResetThresholdSec = hardResetThresholdSec;
            this.adjustmentRatio = adjustmentRatio;
        }

        public static NetworkTimeSystem ServerTimeSystem()
        {
            return new NetworkTimeSystem(0, float.MaxValue);
        }

        public static NetworkTimeSystem ClientTimeSystem()
        {
            return new NetworkTimeSystem();
        }

        internal void Initialize(NetworkManager networkManager)
        {
            this.networkManager = networkManager;
            tickSystem = new NetworkTickSystem(networkManager.networkConfig.tickRate, 0);
            timeSyncFrequencyTicks = (int)(TimeSyncFrequency * networkManager.networkConfig.tickRate);
        }

        public void Update()
        {
            if (!networkManager.isServer && !networkManager.networkClient.isConnected)
            {
                return;
            }
            
            var time = serverTimeSec + currentServerTimeOffset;
            var reset = Advance(networkManager.realTimeProvider.unscaledDeltaTime);
            if (reset)
            {
                tickSystem.Reset(time);
            }
            
            tickSystem.Update(time);
            
#if UNITY_EDITOR || NETCODE_DUEBG
            NetworkDebug.SetValue("Tick", tickSystem.serverTime.tick);
            NetworkDebug.SetValue("Time", string.Format("{0:F}", tickSystem.serverTime.time));
#endif
        }

        private bool Advance(float deltaTime)
        {
            serverTimeSec += deltaTime;
            
            var dif = desiredServerTimeOffset - currentServerTimeOffset;
            var difAbs = Math.Abs(dif);
            if (difAbs > 0)
            {
                if (difAbs > hardResetThresholdSec)
                {
                    serverTimeSec += desiredServerTimeOffset;
                    desiredServerTimeOffset = 0;
                    currentServerTimeOffset = 0;
                    return true;
                }

                var deltaDif = deltaTime * adjustmentRatio;
                if (deltaDif >= difAbs)
                {
                    currentServerTimeOffset = desiredServerTimeOffset;
                }
                else
                {
                    currentServerTimeOffset += deltaDif * Math.Sign(dif);
                }
            }

            return false;
        }

        public void SyncTime(float time)
        {
            var dif = time - serverTimeSec;
            desiredServerTimeOffset = dif - serverBufferSec;
        }

        internal void Shutdown()
        {
            tickSystem = null;
            networkManager = null;
        }
        

#if UNITY_EDITOR
        public void ToString(System.Text.StringBuilder stringBuilder)
        {
            stringBuilder.AppendFormat("{0}:\n", nameof(NetworkTimeSystem));
            stringBuilder.AppendFormat("serverTimeSec: {0:F} currentServerTimeOffset:{1:F} desiredServerTimeOffset:{2:F}", serverTimeSec, currentServerTimeOffset, desiredServerTimeOffset);
            
            stringBuilder.AppendFormat("\n{0}:\n", nameof(NetworkTickSystem));
            stringBuilder.AppendFormat("tick:{0}", tickSystem.serverTime.tick);
        }
#endif
    }
}