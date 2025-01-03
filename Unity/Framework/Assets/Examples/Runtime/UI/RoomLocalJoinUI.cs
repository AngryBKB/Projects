using System.Collections.Generic;
using System.Net;
using Framework.Core.Extention;
using Examples.Lockstep;
using Framework.Core;
using UnityEngine;
using Framework.Core.Game;

namespace Examples
{
    public class RoomLocalJoinUI : UIBase
    {
        public XButton closeBtn;
        public XButton refreshBtn;
        public RoomLocalJoinItem prefab;
        public Transform parent;
        private List<NetworkResponseData> datas;
        private readonly List<RoomLocalJoinItem> items = new List<RoomLocalJoinItem>();

        protected override void OnInit()
        {
            closeBtn.AddListener(Close);
            refreshBtn.AddListener(Refresh);

            NetworkDiscovery.Instance.onReceiveResponse += OnGetDatas;
            Refresh();
        }

        private void OnGetDatas(List<NetworkResponseData> responseDatas)
        {
            if (this == null)
            {
                return;
            }

            datas = responseDatas;
            UpdateView();
        }
        
        private void UpdateView()
        {
            var count = datas != null ? datas.Count : 0;
            for (var i = 0; i < count; i++)
            {
                RoomLocalJoinItem item;
                if (i < items.Count)
                {
                    item = items[i];
                }
                else
                {
                    item = Instantiate(prefab, parent);
                    item.ui = this;
                    items.Add(item);
                }

                item.Show();
                item.Init(datas[i]);
            }

            for (var i = count; i < items.Count ; i++)
            {
                items[i].Hide();
            }
        }

        public void JoinRoom(IPAddress ip, int port)
        {
            LockstepServer.Instance.StartClient(ip, port);
            LockstepServer.Instance.clientSession.onConnect += OnConnect;
        }

        private async void OnConnect()
        {
            var c2s_loginLan = new C2S_LoginLan();
            var player = Player.current;
            c2s_loginLan.name = player.userName;
            
            var s2c_loginLan = await LockstepServer.Instance.clientSession.Call(c2s_loginLan) as S2C_LoginLan;
            player.SetId(s2c_loginLan.id);
            
            RoomManager.Instance.EnterRoom(s2c_loginLan.roomData);
            GameEntry.ui.OpenUI(UIType.Room, true);
            Close();
        }

        private static void Refresh()
        {
            NetworkDiscovery.Instance.FindServer();
        }

        private void Close()
        {
            CloseUI();
        }

        private void OnDestroy()
        {
            if (NetworkDiscovery.hasInstance)
            {
                NetworkDiscovery.Instance.onReceiveResponse -= OnGetDatas;
            }
        }
    }
}