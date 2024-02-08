using System.Collections.Generic;
using Framework.Logger;

namespace Framework.Core
{
    public class Timer
    {
        private readonly HashSet<int> timerIds = new HashSet<int>();
        private readonly MinHeap<TimerInfo, float> timerInfos = new MinHeap<TimerInfo, float>(timer => timer.nextTime);
        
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
                Log.Warning($"rate({rate}) < 0 not allowed");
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
        internal MinHeap<TimerInfo, float> GetInfos()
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