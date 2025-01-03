using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Examples.Lockstep;
using Framework.Core;
using Framework.Core.Extention;
using UnityEngine;
using Framework.Core.Game;
using EventType = Framework.Core.Game.EventType;

namespace Examples
{
    public class RoomUI : UIBase
    {
        public XButton closeBtn;
        public Transform playerParent;
        public RoomPlayerItem prefab;
        private readonly List<RoomPlayerItem> items = new List<RoomPlayerItem>();
        private bool isLAN;
        
        protected override void OnInit()
        {
            closeBtn.AddListenerAsync(Close);
            if (op.args != null && op.args.Length > 0)
            {
                isLAN = (bool) op.args[0];
            }
            
            UpdateRoom();

            GameApplication.events.Add(EventType.OnRoomPlayerEnter, OnRoomChange);
            GameApplication.events.Add(EventType.OnRoomPlayerLeave, OnRoomChange);
        }

        private void OnRoomChange(params object[] args)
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

        protected override void OnClose()
        {
            GameApplication.events.Remove(EventType.OnRoomPlayerEnter, OnRoomChange);
            GameApplication.events.Remove(EventType.OnRoomPlayerLeave, OnRoomChange);
            RoomManager.Instance.Clear();
        }

        private async UniTaskVoid Close()
        {
            NetworkDiscovery.TryDispose();
            if (isLAN)
            {
                var c2s_quit = new C2S_Quit();
                await LockstepServer.Instance.clientSession.Call(c2s_quit);
                LockstepServer.Instance.Close();
            }
            else
            {
                var c2s_leaveRoom = new C2S_LeaveRoom();
                await Player.current.session.Call(c2s_leaveRoom);
            }

            CloseUI();
        }
    }
}