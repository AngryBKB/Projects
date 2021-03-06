using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core
{
    public class TimerManager : Manager<TimerManager>
    {
        private readonly HashSet<int> ids = new HashSet<int>();
        private readonly MinHeap<TimerInfo, float> timerInfos = new MinHeap<TimerInfo, float>(timer => timer.nextTime);

        private TimerManager()
        {
        }

        public override void Update()
        {
            var nowTime = Time.time;
            var nowUnscaledTime = Time.unscaledTime;

            while (true)
            {
                if (timerInfos.count == 0)
                {
                    break;
                }

                var timer = timerInfos.Top();
                if (!ids.Contains(timer.id))
                {
                    timerInfos.Pop();
                    continue;
                }

                var (valid, actioned) = timer.TryAction(nowTime, nowUnscaledTime);
                if (actioned)
                {
                    timerInfos.Pop();
                    if (valid)
                    {
                        timerInfos.Push(timer);
                    }
                    else
                    {
                        ids.Remove(timer.id);
                    }
                }
                else
                {
                    break;
                }
            }
        }

        public void AddTimer(Callback action, float delay, float rate = 0, bool timeScale = true)
        {
            if (action == null)
            {
                Debug.LogWarning("[Timer Manager:AddTimer] action not allowed null");
                return;
            }

            if (rate < 0)
            {
                Debug.LogWarning($"[Timer Manager:AddTimer] rate({rate}) < 0 not allowed");
                return;
            }

            if (ids.Contains(action.GetHashCode()))
            {
                Debug.LogWarning("[Timer Manager:AddTimer] action already exist in timers");
                return;
            }

            var startTime = timeScale ? Time.time : Time.unscaledTime;
            var timer = new TimerInfo(action, startTime, delay, rate, timeScale);

            ids.Add(timer.id);
            timerInfos.Push(timer);
        }

        public bool RemoveTimer(Callback action)
        {
            return action != null && ids.Remove(action.GetHashCode());
        }

        public bool IsExist(Callback action)
        {
            return action != null && ids.Contains(action.GetHashCode());
        }

        public override void Dispose()
        {
            ids.Clear();
            timerInfos.Clear();
            base.Dispose();
        }

#if UNITY_EDITOR
        public override string ToString()
        {
            var builder = new System.Text.StringBuilder();
            builder.AppendLine($"[Timer Manager]---------------------------------------------");
            builder.AppendLine($"TimerInfos({timerInfos.count}):");
            foreach (var info in timerInfos)
            {
                builder.AppendLine($"{info}");
            }

            return builder.ToString().TrimEnd('\n', '\r');
        }
#endif
    }
}