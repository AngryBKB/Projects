using System;
using System.Collections.Generic;

namespace Framework.Core {
    public class TimerManager : Manager<TimerManager> {
        private readonly Dictionary<int, TimerInfo> timerInfos = new Dictionary<int, TimerInfo>();

        private TimerManager() {
        
        }

        public void Update(float deltaTime) {
            List<int> waitingDeleteTimer = new List<int>();
            foreach (var info in timerInfos.Values) {
                if (!info.Update(deltaTime)) {
                    waitingDeleteTimer.Add(info.id);
                }
            }

            foreach (var id in waitingDeleteTimer) {
                var info = timerInfos[id];
                timerInfos.Remove(id);
                PoolManager.Instance.ReleaseClass(info);
            }

#if UNITY_EDITOR
            UpdateContent();
#endif
        }
    
#if UNITY_EDITOR
        private void UpdateContent() {
            System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder();
            stringBuilder.Append("[Timer Manager:TimerInfos] total: " + timerInfos.Count + "\n");
            foreach (var info in timerInfos.Values) {
                stringBuilder.Append(info);
            }
        
            GameManager.Instance.timerManagerContent = stringBuilder.ToString().TrimEnd('\n');
        }
#endif

        public void AddTimer(Callback action, float delay) {
            if (action == null) {
                throw new ArgumentNullException();
            }
        
            if (timerInfos.ContainsKey(action.GetHashCode())) {
                Log.Warning("[Timer Manager:AddTimerRepeating] action already exist in timers!");
                return;
            }
        
            var info = PoolManager.Instance.GetClass<TimerInfo>(action, delay, 0f, false);
            timerInfos.Add(info.id, info);
        }
    
        public void AddTimerRepeating(Callback action, float delay, float rate) {
            if (action == null) {
                throw new ArgumentNullException();
            }
        
            if (rate < 0.015f) {
                throw new Exception("Timer repeat rate has to be larger than frame rate(1/60 or 1/30)!");
            }

            if (timerInfos.ContainsKey(action.GetHashCode())) {
                Log.Warning("[Timer Manager:AddTimerRepeating] action already exist in timers!");
                return;
            }
        
            var info = PoolManager.Instance.GetClass<TimerInfo>(action, delay, rate, true);
            timerInfos.Add(info.id, info);
        }

        public void RemoveTimer(Callback action) {
            int id = action.GetHashCode();
            if (timerInfos.TryGetValue(id, out var info)) {
                timerInfos.Remove(id);
                PoolManager.Instance.ReleaseClass(info);
            }
        }

        public bool IsExist(Callback action) {
            return timerInfos.ContainsKey(action.GetHashCode());
        }

        public override void Dispose() {
            PoolManager.Instance.ReleaseAllClass<TimerInfo>();
            timerInfos.Clear();
        }
    }
}