using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Examples.Lockstep;
using Framework.Core;
using Framework.Core.Extension;
using UnityEngine;
using Framework.Core.Game;

namespace Examples
{
    public class RoomUI : UIBase
    {
        public XButton startBtn;
        public XButton closeBtn;
        public Transform playerParent;
        public RoomPlayerItem prefab;
        private readonly List<RoomPlayerItem> items = new List<RoomPlayerItem>();
        private bool isLAN;

        protected override void OnAwake()
        {
            GameApplication.eventBus.Subscribe<ExampleRoomPlayerEnterEvent>(OnRoomPlayerEnter);
            GameApplication.eventBus.Subscribe<ExampleRoomPlayerLeaveEvent>(OnRoomPlayerLeave);
            GameApplication.eventBus.Subscribe<ExampleSetHomeownerEvent>(OnSetHomeowner);
        }

        protected override void OnInit()
        {
            closeBtn.AddListenerAsync(Close);
            startBtn.AddListener(StartGame);
            if (op.args != null && op.args.Length > 0)
            {
                isLAN = (bool) op.args[0];
            }
            
            UpdateRoom();
        }

        private void OnRoomPlayerEnter(in ExampleRoomPlayerEnterEvent arg)
        {
            OnRoomChange();
        }

        private void OnRoomPlayerLeave(in ExampleRoomPlayerLeaveEvent arg)
        {
            OnRoomChange();
        }
        
        private void OnRoomChange(params object[] args)
        {
            UpdateRoom();
        }

        private void OnSetHomeowner(in ExampleSetHomeownerEvent arg)
        {
            UpdateRoom();
        }

        private void UpdateRoom()
        {
            var playerDatas = RoomManager.Instance.GetPlayerDatas();
            var count = playerDatas.Count;
            for (var i = 0; i < count; i++)
            {
                RoomPlayerItem item;
                if (i < items.Count)
                {
                    item = items[i];
                }
                else
                {
                    item = Instantiate(prefab, playerParent);
                    items.Add(item);
                }

                item.Show();
                item.Init(playerDatas[i]);
            }

            for (var i = count; i < items.Count ; i++)
            {
                items[i].Hide();
            }
        }

        private void StartGame()
        {
            if (isLAN)
            {
                LockstepServer.Instance.ServerEnterGame();
            }
            else
            {
                var c2s_startGame = new C2S_StartGame();
                Player.current.session.Call(c2s_startGame);
            }
        }

        protected override void OnClose()
        {
            RoomManager.Instance.Clear();
        }

        private async UniTaskVoid Close()
        {
            NetworkDiscoveryLockstep.TryShutdown();

            var c2s_leaveRoom = new C2S_LeaveRoom();

            if (isLAN)
            {
                await LockstepServer.Instance.clientSession.Call(c2s_leaveRoom);
                LockstepServer.Instance.Dispose();
            }
            else
            {
                await Player.current.session.Call(c2s_leaveRoom);
            }

            CloseUI();
        }

        private void OnDestroy()
        {
            GameApplication.eventBus.Unsubscribe<ExampleRoomPlayerEnterEvent>(OnRoomPlayerEnter);
            GameApplication.eventBus.Unsubscribe<ExampleRoomPlayerLeaveEvent>(OnRoomPlayerLeave);
            GameApplication.eventBus.Unsubscribe<ExampleSetHomeownerEvent>(OnSetHomeowner);
        }
    }
}