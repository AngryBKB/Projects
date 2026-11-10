using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Examples.Lockstep;
using Framework.Core;
using Framework.Core.Extension;
using UnityEngine;
using Framework.Core.Game;

namespace Examples
{
    public class RoomJoinUI : UIBase
    {
        public XButton closeBtn;
        public XButton refreshBtn;
        public RoomJoinItem prefab;
        public Transform parent;
        private List<RoomSimpleData> datas;
        private readonly List<RoomJoinItem> items = new List<RoomJoinItem>();

        protected override void OnInit()
        {
            closeBtn.AddListener(Close);
            refreshBtn.AddListener(Refresh);
            Player.current.session.Call(new C2S_GetRooms(), OnGetDatas);
        }

        private void OnGetDatas(IResponse response)
        {
            if (this == null)
            {
                return;
            }
            
            datas = ((S2C_GetRooms)response).datas;
            UpdateView();
        }
        
        private void UpdateView()
        {
            var count = datas.Count;
            for (var i = 0; i < count; i++)
            {
                RoomJoinItem item;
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

                item.Activate();
                item.Init(datas[i]);
            }

            for (var i = count; i < items.Count ; i++)
            {
                items[i].Deactivate();
            }
        }

        public async UniTaskVoid JoinRoom(int roomId)
        {
            var c2s_enterRoom = new C2S_EnterRoom();
            c2s_enterRoom.id = roomId;
            var s2c_enterRoom = await Player.current.session.Call(c2s_enterRoom) as S2C_EnterRoom;
            if (s2c_enterRoom.IsSuccess())
            {
                RoomManager.Instance.EnterRoom(s2c_enterRoom.roomData);
                await GameContext.ui.OpenUI(UIType.Room);
                Close();
            }
        }

        private void Refresh()
        {
            Player.current.session.Call(new C2S_GetRooms(), OnGetDatas);
        }

        private void Close()
        {
            CloseUI();
        }
    }
}