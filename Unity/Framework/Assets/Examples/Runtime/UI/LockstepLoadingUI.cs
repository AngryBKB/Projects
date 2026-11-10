using System.Collections.Generic;
using Examples.Lockstep;
using Framework.Core;
using UnityEngine;
using Framework.Core.Game;

namespace Examples
{
    public class LockstepLoadingUI : UIBase
    {
        public Transform parent;
        public LockstepLoadingItem prefab;
        private readonly Dictionary<int, LockstepLoadingItem> items = new Dictionary<int, LockstepLoadingItem>();
        private TimerHandle updateViewTimer;

        protected override void OnInit()
        {
            InitView();
            updateViewTimer = GameContext.timer.AddTimer(UpdateView, 0.2f, 0.2f);
        }

        private void InitView()
        {
            var datas = LockstepManager.Instance.world.gamePlayerDatas.Values;
            foreach (var data in datas)
            {
                var item = Instantiate(prefab, parent);
                item.Activate();
                item.Init(data);

                items.Add(data.id, item);
            }
        }
        
        public void UpdateView()
        {
            var datas = LockstepManager.Instance.world.gamePlayerDatas.Values;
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
            GameContext.timer.RemoveTimer(updateViewTimer);
        }
    }
}