using System.Collections.Generic;
using Framework.Logger;

namespace Framework.Core.Game
{
    public class Timer
    {
        private readonly HashSet<int> timerIds = new HashSet<int>();
        private readonly MinHeap<float, TimerInfo> timerInfos = new MinHeap<float, TimerInfo>(timer => timer.nextTime);
        
        public void Update(float time)
        {
            while (true)
            {
                if (timerInfos.IsEmpty())
                {
                    break;
                }

                var timer = timerInfos.Top();
                if (!timerIds.Contains(timer.id))
                {
                    timerInfos.Pop();
                    continue;
                }

                var (valid, actioned) = timer.TryAction(time);
                if (actioned)
                {
                    timerInfos.Pop();
                    if (valid)
                    {
                        timerInfos.Push(timer);
                    }
                    else
                    {
                        timerIds.Remove(timer.id);
                    }
                }
                else
                {
                    break;
                }
            }
        }

        public void AddTimer(Callback action, float time, float delay, float rate)
        {
            if (action == null)
            {
                Log.Warning("action not allowed null");
                return;
            }

            if (rate < 0)
            {
                Log.WarningFormat("rate({0}) < 0 not allowed", rate);
                return;
            }
            
            if (timerIds.Contains(action.GetHashCode()))
            {
                Log.Warning("action already exist in timers");
                return;
            }

            var timer = new TimerInfo(action, time, delay, rate);

            timerIds.Add(timer.id);
            timerInfos.Push(timer);
        }

        public bool Remove(Callback action)
        {
            return timerIds.Remove(action.GetHashCode());
        }

        public bool IsExist(Callback action)
        {
            return timerIds.Contains(action.GetHashCode());
        }

#if UNITY_EDITOR
        internal MinHeap<float, TimerInfo> GetInfos()
        {
            return timerInfos;
        }
#endif

        public void Dispose()
        {
            timerIds.Clear();
            timerInfos.Clear();
        }
    }
}