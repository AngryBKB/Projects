using System.Collections.Generic;
using System.Net;
using Framework.Core.Extension;
using Examples.Lockstep;
using Framework.Core;
using UnityEngine;
using Framework.Core.Game;
using Cysharp.Threading.Tasks;

namespace Examples
{
    public class RoomLocalJoinUI : UIBase
    {
        public XButton closeBtn;
        public XButton refreshBtn;
        public RoomLocalJoinItem prefab;
        public Transform parent;
        
        private readonly Dictionary<uint, NetworkResponseData> datas = new Dictionary<uint, NetworkResponseData>();
        private readonly List<RoomLocalJoinItem> items = new List<RoomLocalJoinItem>();
        
        public struct NetworkResponseData
        {
            public IPEndPoint endpoint;
            public NetworkDiscoveryResponseLockstep data;
        }

        protected override void OnInit()
        {
            closeBtn.AddListener(Close);
            refreshBtn.AddListener(Refresh);

            NetworkDiscoveryLockstep.instance.findServerEvent.AddListener(OnFindServer);
            Refresh();
        }

        private void OnFindServer(IPEndPoint endPoint, NetworkDiscoveryResponseLockstep response)
        {
            if (!datas.ContainsKey(response.serverId))
            {
                datas.Add(response.serverId, new NetworkResponseData() {endpoint = endPoint, data = response});
            }
            
            UpdateView();
        }
        
        private void UpdateView()
        {
            var count = 0;
            foreach (var data in datas.Values)
            {
                RoomLocalJoinItem item;
                if (count < items.Count)
                {
                    item = items[count];
                }
                else
                {
                    item = Instantiate(prefab, parent);
                    item.ui = this;
                    items.Add(item);
                }

                item.Activate();
                item.Init(data);

                count += 1;
            }

            for (var i = count; i < items.Count ; i++)
            {
                items[i].Deactivate();
            }
        }

        public void JoinRoom(IPAddress ip, int port)
        {
            LockstepServer.Instance.StartClient(ip, port);
            LockstepServer.Instance.clientSession.onConnect += OnConnect;
        }

        private void OnConnect()
        {
            OnConnectAsync().ForgetWithLog(nameof(OnConnect));
        }

        private async UniTask OnConnectAsync()
        {
            var c2s_loginLan = new C2S_LoginLan();
            var player = Player.current;
            c2s_loginLan.name = player.userName;
            
            var s2c_loginLan = await LockstepServer.Instance.clientSession.Call(c2s_loginLan) as S2C_LoginLan;
            player.SetId(s2c_loginLan.id);
            
            RoomManager.Instance.EnterRoom(s2c_loginLan.roomData);
            Close();
            
            await GameContext.ui.OpenUI(UIType.Room, true);
        }

        private void Refresh()
        {
            datas.Clear();
            UpdateView();
            
            refreshBtn.interactable = false;
            NetworkDiscoveryLockstep.instance.StartDiscovery(5);
            InvokeRepeating(nameof(OnEndRefresh), 5, 0);
        }

        private void OnEndRefresh()
        {
            refreshBtn.interactable = true;
            CancelInvoke(nameof(OnEndRefresh));
        }

        private void Close()
        {
            CloseUI();
        }

        private void OnDestroy()
        {
            NetworkDiscoveryLockstep.TryShutdown();
        }
    }
}
