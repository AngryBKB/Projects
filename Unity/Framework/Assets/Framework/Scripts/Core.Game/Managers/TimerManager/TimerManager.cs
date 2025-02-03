using System.Collections.Generic;
using Framework.Logger;
using UnityEngine;

namespace Framework.Core.Game
{
    public class TimerManager : Manager
    {
        private readonly Dictionary<TimerType, Timer> timers = new Dictionary<TimerType, Timer>();

        private enum TimerType : short
        {
            Scaled = 1,
            Unscaled = 2,
        }
        
        protected void Awake()
        {
            timers.Add(TimerType.Scaled, new Timer());
            timers.Add(TimerType.Unscaled, new Timer());
        }

        protected void Update()
        {
            timers[TimerType.Scaled].Update(Time.time);
            timers[TimerType.Unscaled].Update(Time.unscaledTime);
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
                Log.WarningFormat("rate({0}) < 0 not allowed", rate);
                return;
            }

            var timer = timeScale ? timers[TimerType.Scaled] : timers[TimerType.Unscaled];
            var time = timeScale ? Time.time : Time.unscaledTime;

            timer.AddTimer(action, time, delay, rate);
        }

        public bool RemoveTimer(Callback action, bool timeScale = true)
        {
            if (action == null)
            {
                return false;
            }

            var timer = timeScale ? timers[TimerType.Scaled] : timers[TimerType.Unscaled];
            return timer.Remove(action);
        }

        public bool IsExist(Callback action, bool timeScale = true)
        {
            if (action == null)
            {
                return false;
            }
            
            var timer = timeScale ? timers[TimerType.Scaled] : timers[TimerType.Unscaled];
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
            
            var timer = timers[TimerType.Scaled];
            builder.AppendFormat("Timer({0}):\n", timer.GetInfos().GetCount());
            foreach (var info in timer.GetInfos())
            {
                info.ToString(builder);
            }
            
            timer = timers[TimerType.Unscaled];
            builder.AppendFormat("\nUnscaled({0}):\n", timer.GetInfos().GetCount());
            foreach (var info in timer.GetInfos())
            {
                info.ToString(builder);
            }
        }
#endif
    }
}