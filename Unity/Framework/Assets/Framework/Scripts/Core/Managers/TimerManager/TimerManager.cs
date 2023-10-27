using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core
{
    public class TimerManager : Manager
    {
        private readonly Dictionary<int, Timer> timers = new Dictionary<int, Timer>();

        private const int ScaledTimer = 0;
        private const int UnscaledTimer = 1;
        
        protected override void Awake()
        {
            base.Awake();
            timers.Add(ScaledTimer, new Timer());
            timers.Add(UnscaledTimer, new Timer());
        }

        protected override void Update()
        {
            timers[ScaledTimer].Update(Time.time);
            timers[UnscaledTimer].Update(Time.unscaledTime);
        }

        public void AddTimer(Callback action, float delay, float rate = 0, bool timeScale = true)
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

            var timer = timeScale ? timers[ScaledTimer] : timers[UnscaledTimer];
            var time = timeScale ? Time.time : Time.unscaledTime;

            timer.AddTimer(action, time, delay, rate);
        }

        public bool RemoveTimer(Callback action, bool timeScale = true)
        {
            if (action == null)
            {
                return false;
            }

            var timer = timeScale ? timers[ScaledTimer] : timers[UnscaledTimer];
            return timer.Remove(action);
        }

        public bool IsExist(Callback action, bool timeScale = true)
        {
            if (action == null)
            {
                return false;
            }
            
            var timer = timeScale ? timers[ScaledTimer] : timers[UnscaledTimer];
            return timer.IsExist(action);
        }

        public override void Dispose()
        {
            foreach (var timer in timers.Values)
            {
                timer.Dispose();
            }
            timers.Clear();
            base.Dispose();
        }

#if UNITY_EDITOR
        public override void ToString(System.Text.StringBuilder builder)
        {
            builder.AppendLine("Timer Manager:");
            
            var timer = timers[ScaledTimer];
            builder.AppendFormat("Timer({0}):\n", timer.GetInfos().GetCount());
            foreach (var info in timer.GetInfos())
            {
                info.ToString(builder);
            }
            
            timer = timers[UnscaledTimer];
            builder.AppendFormat("\nUnscaled({0}):\n", timer.GetInfos().GetCount());
            foreach (var info in timer.GetInfos())
            {
                info.ToString(builder);
            }
        }
#endif
    }
}