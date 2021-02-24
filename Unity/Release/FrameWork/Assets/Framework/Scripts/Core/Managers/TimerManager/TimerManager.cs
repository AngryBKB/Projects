using System;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core {
    public class TimerManager : Manager<TimerManager> {
        private readonly Dictionary<int, TimerInfo> timerInfos = new Dictionary<int, TimerInfo>();

        private TimerManager() {
        
        }

        public override void Update() {
            var dt = Time.deltaTime;
            var waitingDeleteTimer = new List<int>();
            foreach (var info in timerInfos.Values) {
                if (!info.Update(dt)) {
                    waitingDeleteTimer.Add(info.id);
                }
            }

            foreach (var id in waitingDeleteTimer) {
                var info = timerInfos[id];
                timerInfos.Remove(id);
                PoolManager.Instance.ReleaseClass(info);
            }
        }

        public void AddTimer(Callback action, float delay) {
            if (action == null) {
                Log.Warning("[Timer Manager:AddTimerRepeating] action not allowed null!");
                return;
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
                Log.Warning("[Timer Manager:AddTimerRepeating] action not allowed null!");
                return;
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
            var id = action.GetHashCode();
            if (timerInfos.TryGetValue(id, out var info)) {
                timerInfos.Remove(id);
                PoolManager.Instance.ReleaseClass(info);
            }
        }

        public bool IsExist(Callback action) {
            return timerInfos.ContainsKey(action.GetHashCode());
        }

        public override void Dispose() {
            //PoolManager.Instance.ReleaseAllClass<TimerInfo>();
            timerInfos.Clear();
            base.Dispose();
        }
        
#if UNITY_EDITOR
        public override string ToString() {
            var builder = new System.Text.StringBuilder();
            builder.AppendLine($"[Timer Manager]---------------------------------------------");
            builder.AppendLine($"TimerInfos({timerInfos.Count}):");
            foreach (var info in timerInfos.Values) {
                builder.AppendLine(info.ToString());
            }
        
            return builder.ToString().TrimEnd('\n', '\r');
        }
#endif
    }
}