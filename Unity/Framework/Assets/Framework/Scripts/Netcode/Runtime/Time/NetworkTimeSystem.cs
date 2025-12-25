using System;

namespace Framework.Netcode
{
    public class NetworkTimeSystem
    {
        private NetworkManager networkManager;
        public NetworkTickSystem tickSystem { get; private set; }
        private float serverTimeSec;
        private float serverTimeOffset;

        private float serverBufferSec;
        private float hardResetThresholdSec;
        private float adjustmentRatio;
        internal int timeSyncFrequencyTicks;
        
        private const float TimeSyncFrequency = 1f;
        public const float PingInterval = 2;
        public const float DefaultPingValue = 0.15f;
        private const float DefaultServerBufferSec = 0.05f;
        private const float DefaultHardResetThresholdSec = 0.2f;
        private const float DefaultAdjustmentRatio = 0.1f;

        public NetworkTime serverTime
        {
            get
            {
                return tickSystem.serverTime;
            }
        }
        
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
            
            var reset = Advance(networkManager.realTimeProvider.unscaledDeltaTime);
            if (reset)
            {
                tickSystem.Reset(serverTimeSec);
            }
            
            tickSystem.Update(serverTimeSec);
            
#if UNITY_EDITOR || NETCODE_DEBUG
            NetworkDebug.SetValue("Tick", tickSystem.serverTime.tick);
            NetworkDebug.SetValue("Time", string.Format("{0:F}", tickSystem.serverTime.time));
#endif
        }

        private bool Advance(float deltaTime)
        {
            serverTimeSec += deltaTime;
            
            var offsetAbs = Math.Abs(serverTimeOffset);
            if (offsetAbs > 0)
            {
                if (offsetAbs > hardResetThresholdSec)
                {
                    AdvanceOffset(serverTimeOffset);
                    return true;
                }

                var deltaDif = deltaTime * adjustmentRatio;
                if (deltaDif >= offsetAbs)
                {
                    AdvanceOffset(serverTimeOffset);
                }
                else
                {
                    var deltaOffset = deltaDif * Math.Sign(serverTimeOffset);
                    AdvanceOffset(deltaOffset);
                }
            }

            return false;
        }

        private void AdvanceOffset(float timeOffset)
        {
            serverTimeSec += timeOffset;
            serverTimeOffset -= timeOffset;
        }

        public void SyncTime(float time)
        {
            var dif = time - serverTimeSec;
            serverTimeOffset = dif - serverBufferSec;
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
            stringBuilder.AppendFormat("serverTimeSec: {0:F} serverTimeOffset:{1:F}", serverTimeSec, serverTimeOffset);
            
            stringBuilder.AppendFormat("\n{0}:\n", nameof(NetworkTickSystem));
            stringBuilder.AppendFormat("tick:{0}", tickSystem.serverTime.tick);
        }
#endif
    }
}