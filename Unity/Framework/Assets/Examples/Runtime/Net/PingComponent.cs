using Framework.EntityComponent;

#if !Server
using UnityEngine;
#endif

namespace Examples
{
#if !Server
    public class PingComponent : ComponentBase, IAwakeSystem, IUpdateSystem
    {
        private SessionComponent sessionComponent;
        private NetTime netTime;

        private readonly float interval = 5;
        private float time;
        private bool isInPing;

        public void Awake()
        {
            sessionComponent = entity.GetComponent<SessionComponent>();
            isInPing = true;
        }

        public void Start()
        {
            time = interval;
            isInPing = false;
            netTime = Network.current.netTime;
        }

        public void Update()
        {
            if (isInPing || sessionComponent.session == null)
            {
                return;
            }

            time += UnityEngine.Time.unscaledDeltaTime;
            if (time > interval)
            {
                time -= interval;
                Ping();
            }
        }

        private void Ping()
        {
            isInPing = true;
            var c2s_ping = new C2S_Ping
            {
                clientTime = Time.realtimeSinceStartupAsDouble,
                ping = netTime.ping
            };

            sessionComponent.Call(c2s_ping, response =>
            {
                var s2c_ping = (S2C_Ping) response;
                netTime.AddRtt((float) (Time.realtimeSinceStartupAsDouble - s2c_ping.clientTime));
                netTime.SyncTime(s2c_ping.serverTime);
                isInPing = false;
            });
            
            sessionComponent.session.ForceUpdate();
        }
    }
#else
    public class PingComponent : ComponentBase, IAwakeSystem, IUpdateSystem
    {
        private double lastReceivePing;
        private float maxWaitTime = 20;
        private float time;
        private float ping;
        
        public void Awake()
        {
            ResetTime();
        }

        public void Update()
        {
            time += Time.deltaTime;
            if (time - lastReceivePing > maxWaitTime)
            {
                var player = (Player)entity;
                player.OnPingTimeout();
            }
        }

        public void ReceivePing(float p)
        {
            ping = p;
            ResetTime();
        }

        private void ResetTime()
        {
            lastReceivePing = Time.time;
        }
    }
#endif
}