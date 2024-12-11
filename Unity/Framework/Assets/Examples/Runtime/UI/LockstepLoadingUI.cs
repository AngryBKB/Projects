using System.Collections.Generic;
using Examples.Lockstep;
using Framework.Core;
using UnityEngine;

namespace Examples
{
    public class LockstepLoadingUI : UIBase
    {
        public Transform parent;
        public LockstepLoadingItem prefab;
        private readonly Dictionary<int, LockstepLoadingItem> items = new Dictionary<int, LockstepLoadingItem>();
        private bool isLAN;

        protected override void OnInit()
        {
            if (op.args != null && op.args.Length > 0)
            {
                isLAN = (bool) op.args[0];
            }
            
            InitView();
            GameEntry.timer.AddTimer(UpdateView, 0.2f, 0.2f);
        }

        private void InitView()
        {
            Dictionary<int, GamePlayerData>.ValueCollection datas;
            if (isLAN)
            {
                datas = LockstepServer.Instance.world.gamePlayerDatas.Values;
            }
            else
            {
                datas = LockstepManager.Instance.world.gamePlayerDatas.Values;
            }

            foreach (var data in datas)
            {
                var item = Instantiate(prefab, parent);
                item.Show();
                item.Init(data);

                items.Add(data.id, item);
            }
        }
        
        public void UpdateView()
        {
            Dictionary<int, GamePlayerData>.ValueCollection datas;
            if (isLAN)
            {
                datas = LockstepServer.Instance.world.gamePlayerDatas.Values;
            }
            else
            {
                datas = LockstepManager.Instance.world.gamePlayerDatas.Values;
            }
            
            foreach (var data in datas)
            {
                if (items.TryGetValue(data.id, out var item))
                {
                    item.UpdateValue(data);
                }
            }
        }

        protected override void OnClose()
        {
            GameEntry.timer.RemoveTimer(UpdateView);
        }
    }
}