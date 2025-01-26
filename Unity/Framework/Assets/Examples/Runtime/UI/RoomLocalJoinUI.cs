using System.Collections.Generic;
using System.Net;
using Framework.Core.Extention;
using Examples.Lockstep;
using Framework.Core;
using UnityEngine;
using Framework.Core.Game;
using Framework.Netcode;

namespace Examples
{
    public class RoomLocalJoinUI : UIBase
    {
        public XButton closeBtn;
        public XButton refreshBtn;
        public RoomLocalJoinItem prefab;
        public Transform parent;
        
        private NetworkDiscoveryLockstep networkDiscovery;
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

            networkDiscovery = GetComponent<NetworkDiscoveryLockstep>();
            networkDiscovery.findServerEvent.AddListener(OnFindServer);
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

                item.Show();
                item.Init(data);

                count += 1;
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

        private void Refresh()
        {
            networkDiscovery.StartDiscovery();
        }

        private void Close()
        {
            CloseUI();
        }

        private void OnDestroy()
        {
            networkDiscovery.findServerEvent.RemoveListener(OnFindServer);
        }
    }

    public class NetworkDiscoveryLockstep : NetworkDiscoveryBase<NetworkDiscoveryRequest, NetworkDiscoveryResponseLockstep>
    {
        [SerializeField]
        public FindServerEvent<NetworkDiscoveryResponseLockstep> findServerEvent = new FindServerEvent<NetworkDiscoveryResponseLockstep>();

        protected override NetworkDiscoveryResponseLockstep ProcessRequest(IPEndPoint remoteEndPoint, in NetworkDiscoveryRequest request)
        {
            var response = new NetworkDiscoveryResponseLockstep();
            response.serverId = serverId;
            LockstepServer.Instance.GetRoomLocalSimpleData(ref response.data);
            
            return response;
        }

        protected override NetworkDiscoveryRequest GetRequest()
        {
            return new NetworkDiscoveryRequest();
        }

        protected override void ProcessResponse(IPEndPoint remoteEndPoint, in NetworkDiscoveryResponseLockstep response)
        {
            findServerEvent.Invoke(remoteEndPoint, response);
        }
    }

    public struct NetworkDiscoveryResponseLockstep : INetworkDiscoveryResponse
    {
        public uint serverId;
        public RoomLocalSimpleData data;
    }
}