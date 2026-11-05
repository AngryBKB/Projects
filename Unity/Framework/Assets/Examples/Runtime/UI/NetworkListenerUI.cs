using System.Collections.Generic;
using Framework.Core;
using Framework.Core.Game;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class NetworkListenerUI : UIBase
    {
        private const float ReconnectMaskDelaySeconds = 3f;

        [SerializeField]
        private GameObject mask;

        [SerializeField]
        private GameObject reconnectOverlay;

        [SerializeField]
        private Text reconnectText;
        
        private int connectingCount;
        private float maskElapsed = -1f;
        private float reconnectElapsed = -1f;
        private bool reconnectMaskShown;
        private readonly HashSet<ushort> noReconnectingCode = new HashSet<ushort>() { MessageCode.C2S_Ping, MessageCode.S2C_Ping };
        
        protected override void OnAwake()
        {
            GameApplication.events.Add(NetEventType.OnNetCall, OnNetCall);
            GameApplication.events.Add(NetEventType.OnNetSend, OnNetSend);
            GameApplication.events.Add(NetEventType.OnNetResponse, OnNetResponse);
            
            mask.SetActive(false);
            if (reconnectOverlay != null)
            {
                reconnectOverlay.SetActive(false);
            }
        }

        private void Update()
        {
            var show = Held(ref maskElapsed, mask.activeSelf)
                || Held(ref reconnectElapsed, IsReconnecting());
            if (show)
            {
                ShowReconnectOverlay();
            }
            else
            {
                HideReconnectOverlay();
            }
        }

        private static bool Held(ref float elapsed, bool active)
        {
            if (!active)
            {
                elapsed = -1f;
                return false;
            }

            if (elapsed < 0f)
            {
                elapsed = 0f;
            }

            elapsed += Time.unscaledDeltaTime;
            return elapsed >= ReconnectMaskDelaySeconds;
        }

        private static bool IsReconnecting()
        {
            var player = Player.current;
            if (player == null)
            {
                return false;
            }

            var connection = player.GetComponent<ClientConnection>();
            if (connection == null)
            {
                return false;
            }

            return connection.state == ConnectionState.Reconnecting
                || connection.state == ConnectionState.Authenticating;
        }

        private void ShowReconnectOverlay()
        {
            if (reconnectOverlay == null || reconnectMaskShown)
            {
                return;
            }

            reconnectMaskShown = true;
            if (reconnectText != null)
            {
                reconnectText.text = GameEntry.localization.Get("Tips_Reconnecting");
            }

            reconnectOverlay.SetActive(true);
            GameEntry.ui.AddMaskEscapeCount();
        }

        private void HideReconnectOverlay()
        {
            if (!reconnectMaskShown)
            {
                return;
            }

            reconnectMaskShown = false;
            if (reconnectOverlay != null)
            {
                reconnectOverlay.SetActive(false);
            }

            GameEntry.ui.RemoveMaskEscapeCount();
        }

        private void OnNetCall(params object[] args)
        {
            var request = (IRequest)args[0];
            var code = MessageTypeHelper.GetCode(request.GetType());
            if (!noReconnectingCode.Contains(code))
            {
                AddConnectingCount(1);
            }
        }

        private void OnNetSend(params object[] args)
        {
            
        }
        
        private void OnNetResponse(params object[] args)
        {
            var response = (IResponse)args[0];
            var error = response.error;
            if (error != 0)
            {
                var config = GameEntry.config.Get<NetErrorConfig>(error);
                var str = GameEntry.localization.Get(config.Tip);
                Confirm.Show(str);
            }
            
            if (response is S2C_Reconnect)
            {
                ClearConnectingCount();
                return;
            }

            var code = MessageTypeHelper.GetCode(response.GetType());
            if (!noReconnectingCode.Contains(code))
            {
                AddConnectingCount(-1);
            }
        }

        public void ClearConnectingCount()
        {
            var showing = mask.activeSelf;
            connectingCount = 0;
            maskElapsed = -1f;
            if (showing)
            {
                OnConnectingCountZero();
            }
        }

        private void AddConnectingCount(int add)
        {
            var oldCount = connectingCount;
            connectingCount += add;
            if (oldCount >= 1 && connectingCount == 0)
            {
                OnConnectingCountZero();
            }
            else if (oldCount == 0 && connectingCount >= 1)
            {
                OnConnectingCountOne();
            }
        }
        
        private void OnConnectingCountZero()
        {
            mask.SetActive(false);
            GameEntry.ui.RemoveMaskEscapeCount();
        }
        
        private void OnConnectingCountOne()
        {
            mask.SetActive(true);
            GameEntry.ui.AddMaskEscapeCount();
        }

        private void OnDestroy()
        {
            GameApplication.events.Remove(NetEventType.OnNetCall, OnNetCall);
            GameApplication.events.Remove(NetEventType.OnNetSend, OnNetSend);
            GameApplication.events.Remove(NetEventType.OnNetResponse, OnNetResponse);
        }
    }
}