using Framework.ECS;

namespace Examples
{
#if !Server
    public class PingComponent : ComponentBase, IAwakeSystem, IUpdateSystem
    {
        private SessionComponent sessionComponent;

        private float interval = 5;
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
        }

        public void Update()
        {
            if (isInPing || sessionComponent.session == null)
            {
                return;
            }

            time += UnityEngine.Time.deltaTime;
            if (time > interval)
            {
                time = 0;
                Ping();
            }
        }

        private void Ping()
        {
            isInPing = true;
            var c2s_ping = new C2S_Ping
            {
                time = Player.current.time.time,
            };

            sessionComponent.Call(c2s_ping, response =>
            {
                var s2c_ping = (S2C_Ping) response;
                Player.current.time.ping = (float) (Player.current.time.time - s2c_ping.clientTime);
                Player.current.time.time = s2c_ping.serverTime;
                isInPing = false;
            });
            
            sessionComponent.session.ForceUpdate();
        }
    }
#else
    public class PingComponent : ComponentBase, IUpdateSystem
    {
        private double lastReceivePing;
        private float maxWaitTime = 20;
        private float time;
        private float ping;
        
        public void Start()
        {
            
        }

        public void Update()
        {
            time += Time.deltaTime;
            if (time - lastReceivePing > maxWaitTime)
            {
                
            }
        }

        public void ReceivePing(float p)
        {
            ping = p;
            lastReceivePing = Time.time;
        }
    }
#endif
}