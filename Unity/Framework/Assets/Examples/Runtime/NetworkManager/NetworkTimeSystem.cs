using System;

namespace Examples
{
    public class NetworkTimeSystem
    {
        private NetworkManager networkManager;
        public NetworkTickSystem networkTickSystem { get; private set; }
        private float serverTimeSec;
        private float desiredServerTimeOffset;
        private float currentServerTimeOffset;

        private float serverBufferSec;
        private float hardResetThresholdSec;
        private float adjustmentRatio;
        private int timeSyncFrequencyTicks;
        
        private const float TimeSyncFrequency = 1f;
        private const float DefaultServerBufferSec = 0.05f;
        private const float DefaultHardResetThresholdSec = 0.2f;
        private const float DefaultAdjustmentRatio = 0.01f;
        
        public float serverTime
        {
            get
            {
                return serverTimeSec + currentServerTimeOffset;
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

        public void Initialize(NetworkManager networkManager)
        {
            this.networkManager = networkManager;
            networkTickSystem = new NetworkTickSystem(networkManager.networkConfig.tickRate, 0);
            timeSyncFrequencyTicks = (int)(TimeSyncFrequency * networkManager.networkConfig.tickRate);
            if (this.networkManager.isServer)
            {
                networkTickSystem.onTick += OnTick;
            }
        }

        public void Update()
        {
            if (!networkManager.isServer && !networkManager.localClient.isConnected)
            {
                return;
            }
            
            var reset = Advance(networkManager.realTimeProvider.unscaledDeltaTime);
            if (reset)
            {
                networkTickSystem.Reset(serverTime);
            }
            
            networkTickSystem.Update(serverTime);
        }

        private void OnTick()
        {
            if (networkManager.isServer && networkTickSystem.serverTime.tick % timeSyncFrequencyTicks == 0)
            {
                var message = new TimeSyncMessage();
                message.tick = networkTickSystem.serverTime.tick;

                networkManager.connectionManager.SendMessage(message, networkManager.connectionManager.GetConnectedClientIds());
            }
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
            if (networkManager.isServer)
            {
                networkTickSystem.onTick -= OnTick;
            }

            networkManager = null;
        }
        

#if UNITY_EDITOR
        public void ToString(System.Text.StringBuilder stringBuilder)
        {
            stringBuilder.AppendFormat("{0}:\n", nameof(NetworkTimeSystem));
            stringBuilder.AppendFormat("serverTimeSec: {0:F} currentServerTimeOffset:{1:F} desiredServerTimeOffset:{2:F}", serverTimeSec, currentServerTimeOffset, desiredServerTimeOffset);
            
            stringBuilder.AppendFormat("\n{0}:\n", nameof(NetworkTickSystem));
            stringBuilder.AppendFormat("tick:{0}", networkTickSystem.serverTime.tick);
        }
#endif
    }
}