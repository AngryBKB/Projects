using System;
using Framework.Core;
using Framework.Core.Extension;
using Framework.Core.Game;
using Framework.EntityComponent;
using UnityEngine;

namespace Examples
{
    public class ClientConnection : ComponentBase, IAwakeSystem, IUpdateSystem, IDestroySystem
    {
        private readonly System.Random jitter = new System.Random();
        private SessionComponent sessionComponent;
        private ISession replacingOld;
        private string token;
        private string host;
        private int port;
        private DateTime deadline;
        private float waitLeft;
        private float authElapsed;
        private int attemptIndex;
        private bool attemptOpen;
        private bool ending;
        private bool abandoned;
        private bool announced;

        public ConnectionState state { get; private set; }

        public void Awake()
        {
            sessionComponent = entity.GetComponent<SessionComponent>();
            sessionComponent.onConnect += OnConnect;
            sessionComponent.onDisconnect += OnDisconnect;
            GameApplication.events.Add(GameApplicationEventType.OnApplicationFocus, OnApplicationFocus);
            GameApplication.events.Add(GameApplicationEventType.OnApplicationPause, OnApplicationPause);
        }
        
        private void OnApplicationFocus(params object[] args)
        {
            var focus = (bool)args[0];
            if (focus)
            {
                OnForeground();
            }
        }
        
        private void OnApplicationPause(params object[] args)
        {
            var pause = (bool)args[0];
            if (!pause)
            {
                OnForeground();
            }
        }

        public static bool AllowOutgoing(Entity entity, object message)
        {
            if (message is C2S_Login || message is C2S_Reconnect)
            {
                return true;
            }

            var connection = entity != null ? entity.GetComponent<ClientConnection>() : null;
            if (connection == null)
            {
                return true;
            }

            return connection.state == ConnectionState.Disconnected
                || connection.state == ConnectionState.Connecting
                || connection.state == ConnectionState.Connected
                || connection.state == ConnectionState.Restoring;
        }

        public void BeginFreshLogin()
        {
            ending = false;
            abandoned = false;
            attemptOpen = false;
            announced = false;
            ClearToken();
            StopPing();
            state = ConnectionState.Connecting;
        }

        public void CompleteLogin(string reconnectToken, string ip, int portNumber)
        {
            host = ip;
            port = portNumber;
            if (!string.IsNullOrEmpty(reconnectToken))
            {
                SaveToken(reconnectToken);
            }

            if (state == ConnectionState.Connecting)
            {
                state = ConnectionState.Connected;
            }
        }

        public void NotifyKicked()
        {
            End(ConnectionState.Kicked, "Tips_Kicked");
        }

        public void Abandon()
        {
            abandoned = true;
            ending = true;
            attemptOpen = false;
            ClearToken();
            StopPing();
            state = ConnectionState.Disconnected;
        }

        private void OnForeground()
        {
            if (abandoned || ending)
            {
                return;
            }

            if (state == ConnectionState.Reconnecting && !attemptOpen)
            {
                waitLeft = 0f;
            }
        }

        public void Update()
        {
            if (abandoned || ending)
            {
                return;
            }

            if (state == ConnectionState.Authenticating)
            {
                authElapsed += Time.unscaledDeltaTime;
                if (authElapsed >= ReconnectPolicy.RequestTimeoutSeconds)
                {
                    CloseAttempt();
                }

                return;
            }

            if (state != ConnectionState.Reconnecting || attemptOpen)
            {
                return;
            }

            if (DateTime.UtcNow >= deadline)
            {
                End(ConnectionState.Failed, "Tips_ReconnectFailed");
                return;
            }

            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                return;
            }

            waitLeft -= Time.unscaledDeltaTime;
            if (waitLeft > 0f)
            {
                return;
            }

            OpenAttempt();
        }

        private void OnConnect()
        {
            if (abandoned || ending || !attemptOpen || state != ConnectionState.Reconnecting)
            {
                return;
            }

            if (!Transition(ConnectionState.Authenticating))
            {
                return;
            }

            authElapsed = 0f;
            var request = new C2S_Reconnect();
            request.reconnectToken = token;
            sessionComponent.Call(request, OnReconnectResponse);
        }

        private void OnDisconnect()
        {
            if (abandoned || ending)
            {
                return;
            }

            if (replacingOld != null && sessionComponent.session == replacingOld)
            {
                return;
            }

            if (state == ConnectionState.Connected)
            {
                if (!CanReconnect())
                {
                    End(ConnectionState.SessionExpired, "Tips_SessionExpired");
                    return;
                }

                StartWaiting();
                return;
            }

            if (attemptOpen && (state == ConnectionState.Reconnecting || state == ConnectionState.Authenticating))
            {
                attemptOpen = false;
                if (state == ConnectionState.Authenticating)
                {
                    Transition(ConnectionState.Reconnecting);
                }

                ScheduleNext();
            }
            else if (state == ConnectionState.Connecting)
            {
                Transition(ConnectionState.Disconnected);
            }
        }

        private void OnReconnectResponse(IResponse response)
        {
            if (abandoned || ending || state != ConnectionState.Authenticating)
            {
                return;
            }

            var reconnect = response as S2C_Reconnect;
            if (reconnect == null)
            {
                CloseAttempt();
                return;
            }

            if (reconnect.error == 0)
            {
                attemptOpen = false;
                if (!string.IsNullOrEmpty(reconnect.reconnectToken))
                {
                    SaveToken(reconnect.reconnectToken);
                }

                Network.current.netTime.SyncTime(reconnect.time);
                Network.current.netTime.SetTimeZoneFromTicks(reconnect.timeZoneFromTicks);
                var player = entity as Player;
                if (player != null && reconnect.player != null)
                {
                    player.ApplyServerData(reconnect.player);
                }

                StopPing();
                StartPing();
                if (Transition(ConnectionState.Restoring))
                {
                    Transition(ConnectionState.Connected);
                }

                return;
            }

            if (ReconnectPolicy.IsTerminalReconnectError(reconnect.error))
            {
                attemptOpen = false;
                if (ReconnectPolicy.IsKickedError(reconnect.error))
                {
                    End(ConnectionState.Kicked, "Tips_Kicked");
                }
                else
                {
                    End(ConnectionState.SessionExpired, "Tips_SessionExpired");
                }

                return;
            }

            CloseAttempt();
        }

        private bool CanReconnect()
        {
            var player = entity as Player;
            return player != null && player.mode == ConnectionMode.Online && !string.IsNullOrEmpty(token);
        }

        private void StartWaiting()
        {
            StopPing();
            deadline = DateTime.UtcNow.AddSeconds(ReconnectPolicy.TotalSeconds);
            attemptIndex = 0;
            waitLeft = ReconnectPolicy.DelaySeconds(0, NextJitter());
            attemptOpen = false;
            if (!Transition(ConnectionState.Reconnecting))
            {
                return;
            }

            if (!announced)
            {
                announced = true;
                FloatingTextUI.ShowFloatingTextByKey("Tips_Reconnecting");
            }
        }

        private void OpenAttempt()
        {
            if (attemptOpen || ending)
            {
                return;
            }

            attemptOpen = true;
            authElapsed = 0f;
            ISession next;
            if (!string.IsNullOrEmpty(host) && port > 0)
            {
                next = GameEntry.net.ConnectWith(host, port);
            }
            else
            {
                next = GameEntry.net.Connect();
            }

            if (next == null)
            {
                attemptOpen = false;
                ScheduleNext();
                return;
            }

            ReplaceSession(next);
        }

        private void CloseAttempt()
        {
            if (!attemptOpen)
            {
                ScheduleNext();
                return;
            }

            var current = sessionComponent.session;
            if (current == null)
            {
                attemptOpen = false;
                ScheduleNext();
                return;
            }

            current.Close();
        }

        private void ScheduleNext()
        {
            if (abandoned || ending)
            {
                return;
            }

            if (DateTime.UtcNow >= deadline)
            {
                End(ConnectionState.Failed, "Tips_ReconnectFailed");
                return;
            }

            attemptIndex++;
            waitLeft = ReconnectPolicy.DelaySeconds(attemptIndex, NextJitter());
            if (state == ConnectionState.Authenticating)
            {
                Transition(ConnectionState.Reconnecting);
            }
        }

        private void ReplaceSession(ISession next)
        {
            var old = sessionComponent.session;
            replacingOld = old;
            if (old != null && !ReferenceEquals(old, next))
            {
                old.Close();
            }

            sessionComponent.SetSession(next);
            replacingOld = null;
        }

        private void End(ConnectionState terminal, string tipKey)
        {
            if (ending || abandoned)
            {
                return;
            }

            ending = true;
            attemptOpen = false;
            ClearToken();
            StopPing();
            var current = sessionComponent.session;
            if (current != null)
            {
                current.Close();
            }

            if (!Transition(terminal))
            {
                state = terminal;
            }

            if (GameEntry.ui.GetUI(UIType.NetworkListener, out var ui) && ui is NetworkListenerUI listener)
            {
                listener.ClearConnectingCount();
            }

            var player = entity as Player;
            if (player != null)
            {
                player.ShowDisconnected(GameEntry.localization.Get(tipKey));
            }
        }

        private bool Transition(ConnectionState next)
        {
            if (!ReconnectPolicy.CanTransition(state, next))
            {
                return false;
            }

            state = next;
            return true;
        }

        private void SaveToken(string value)
        {
            token = value;
            GameEntry.settings.SetString(Keys.Player_ReconnectToken.WithApplicationPath(), value);
        }

        private void ClearToken()
        {
            token = null;
            GameEntry.settings.DeleteKey(Keys.Player_ReconnectToken.WithApplicationPath());
        }

        private void StopPing()
        {
            var ping = entity.GetComponent<PingComponent>();
            if (ping != null)
            {
                ping.Stop();
            }
        }

        private void StartPing()
        {
            var ping = entity.GetComponent<PingComponent>();
            if (ping != null)
            {
                ping.Start();
            }
        }

        private float NextJitter()
        {
            return (float)jitter.NextDouble();
        }

        public void OnDestroy()
        {
            GameApplication.events.Remove(GameApplicationEventType.OnApplicationFocus, OnApplicationFocus);
            GameApplication.events.Remove(GameApplicationEventType.OnApplicationPause, OnApplicationPause);
        }
    }
}
