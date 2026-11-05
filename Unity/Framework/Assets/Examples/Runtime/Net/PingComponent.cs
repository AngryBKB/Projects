using Framework.Core.Game;
using Framework.EntityComponent;
using Framework.Network;
using UnityEngine;

namespace Examples
{
    public class PingComponent : ComponentBase, IAwakeSystem, IUpdateSystem, IDestroySystem
    {
        private SessionComponent sessionComponent;
        private NetTime netTime;
        private SilenceTimer silence;
        private float sendElapsed;
        private bool running;
        private bool subscribed;

        public void Awake()
        {
            sessionComponent = entity.GetComponent<SessionComponent>();
        }

        public void Start()
        {
            Stop();
            running = true;
            sendElapsed = 0f;
            netTime = Network.current.netTime;
            silence = new SilenceTimer(HeartbeatConfig.ClientSilenceTimeoutSeconds, HeartbeatConfig.MaxSliceSeconds);
            silence.Notify();
            Subscribe();
        }

        public void Stop()
        {
            running = false;
            sendElapsed = 0f;
            Unsubscribe();
        }

        public void Update()
        {
            if (!running || sessionComponent.session == null)
            {
                return;
            }

            var delta = Time.unscaledDeltaTime;
            if (delta > HeartbeatConfig.MaxSliceSeconds)
            {
                delta = HeartbeatConfig.MaxSliceSeconds;
            }

            silence.TimeoutSeconds = HeartbeatConfig.ClientSilenceTimeoutSeconds;
            silence.MaxSliceSeconds = HeartbeatConfig.MaxSliceSeconds;
            if (silence.Tick(delta))
            {
                StopAndClose();
                return;
            }

            sendElapsed += delta;
            if (sendElapsed < HeartbeatConfig.ClientSendIntervalSeconds)
            {
                return;
            }

            sendElapsed = 0f;
            Ping();
        }

        public void OnDestroy()
        {
            running = false;
            Unsubscribe();
        }

        private void Ping()
        {
            var c2s_ping = new C2S_Ping
            {
                clientTime = Time.realtimeSinceStartupAsDouble,
                ping = netTime.ping
            };

            sessionComponent.Call(c2s_ping, response =>
            {
                if (!running || netTime == null || !(response is S2C_Ping s2c_ping))
                {
                    return;
                }

                netTime.AddRtt((float)(Time.realtimeSinceStartupAsDouble - s2c_ping.clientTime));
                netTime.SyncTime(s2c_ping.serverTime);
            });

            if (sessionComponent.session != null)
            {
                sessionComponent.session.ForceUpdate();
            }
        }

        private void StopAndClose()
        {
            running = false;
            Unsubscribe();
            sessionComponent.Close();
        }

        private void Subscribe()
        {
            var session = sessionComponent.session;
            if (subscribed || session == null)
            {
                return;
            }

            session.onMessage += OnMessage;
            session.onResponse += OnResponse;
            session.onRequest += OnRequest;
            subscribed = true;
        }

        private void Unsubscribe()
        {
            if (!subscribed)
            {
                return;
            }

            var session = sessionComponent.session;
            if (session != null)
            {
                session.onMessage -= OnMessage;
                session.onResponse -= OnResponse;
                session.onRequest -= OnRequest;
            }

            subscribed = false;
        }

        private void OnMessage(IMessage message)
        {
            NotifySilence();
        }

        private void OnResponse(IResponse response)
        {
            NotifySilence();
        }

        private void OnRequest(IRequest request)
        {
            NotifySilence();
        }

        private void NotifySilence()
        {
            if (silence != null)
            {
                silence.Notify();
            }
        }
    }
}
