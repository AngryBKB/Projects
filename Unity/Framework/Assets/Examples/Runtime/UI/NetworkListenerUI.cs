using System.Collections.Generic;
using Framework.Core;
using Framework.Core.Game;
using UnityEngine;

namespace Examples
{
    public class NetworkListenerUI : UIBase
    {
        [SerializeField]
        private GameObject mask;
        
        private int connectingCount;
        private readonly HashSet<ushort> noReconnectingCode = new HashSet<ushort>() { MessageCode.C2S_Ping, MessageCode.S2C_Ping };
        
        protected override void OnAwake()
        {
            GameApplication.events.Add(NetEventType.OnNetCall, OnNetCall);
            GameApplication.events.Add(NetEventType.OnNetSend, OnNetSend);
            GameApplication.events.Add(NetEventType.OnNetResponse, OnNetResponse);
            
            mask.SetActive(false);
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
            
            var code = MessageTypeHelper.GetCode(response.GetType());
            if (!noReconnectingCode.Contains(code))
            {
                AddConnectingCount(-1);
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