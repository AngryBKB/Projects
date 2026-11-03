using Framework.EntityComponent;
using Framework.Network;

namespace Examples
{
    public class PingComponent : ComponentBase, IAwakeSystem, IUpdateSystem
    {
        private SilenceTimer silence;
        private bool timedOut;

        public void Awake()
        {
            silence = new SilenceTimer(HeartbeatConfig.ServerSilenceTimeoutSeconds, HeartbeatConfig.MaxSliceSeconds);
            silence.Notify();
        }

        public void Update()
        {
            if (timedOut)
            {
                return;
            }

            silence.TimeoutSeconds = HeartbeatConfig.ServerSilenceTimeoutSeconds;
            silence.MaxSliceSeconds = HeartbeatConfig.MaxSliceSeconds;
            if (silence.Tick(Time.deltaTime))
            {
                timedOut = true;
                var player = (Player)entity;
                player.OnPingTimeout();
            }
        }

        public void ReceivePing(float _)
        {
            NotifyActivity();
        }

        public void SetWatching(bool watching)
        {
            if (watching)
            {
                timedOut = false;
                if (silence != null)
                {
                    silence.Notify();
                }
            }
            else
            {
                timedOut = true;
            }
        }

        public void NotifyActivity()
        {
            if (silence != null)
            {
                silence.Notify();
            }
        }
    }
}
