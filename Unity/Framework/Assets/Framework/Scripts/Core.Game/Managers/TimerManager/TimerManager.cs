using System;
using System.Collections.Generic;
using Framework.Logger;
using UnityEngine;

namespace Framework.Core.Game
{
    public class TimerManager : Manager
    {
        private readonly HierarchicalTimerWheel[] timers = new HierarchicalTimerWheel[2];

        private const int TimerScaledType = 0;
        private const int TimerUnscaledType = 1;

        private class ScaledTimeProvider : ITimeProvider
        {
            public double time
            {
                get { return Time.timeAsDouble; }
            }

            public float deltaTime
            {
                get { return Time.deltaTime; }
            }
        }

        private class UnscaledTimeProvider : ITimeProvider
        {
            public double time
            {
                get { return Time.unscaledTimeAsDouble; }
            }

            public float deltaTime
            {
                get { return Time.unscaledDeltaTime; }
            }
        }

        protected void Awake()
        {
            var levels = new List<TimerWheelLevel>
            {
                new(100, 10),
                new(60, 1000),
                new(60, 60000),
                new(24, 3600000)
            };
            
            timers[TimerScaledType] = new HierarchicalTimerWheel(new ScaledTimeProvider(), levels);
            timers[TimerUnscaledType] = new HierarchicalTimerWheel(new UnscaledTimeProvider(), levels);
        }

        private void Update()
        {
            timers[TimerScaledType].Update();
            timers[TimerUnscaledType].Update();
        }

        public TimerHandle AddTimer(Callback action, float delay, float rate = 0)
        {
            var timer = timers[TimerScaledType];
            return AddTimerInternal(timer, action, delay, rate);
        }
        
        public TimerHandle AddTimerUnscaled(Callback action, float delay, float rate = 0)
        {
            var timer = timers[TimerUnscaledType];
            return AddTimerInternal(timer, action, delay, rate);
        }

        private static TimerHandle AddTimerInternal(HierarchicalTimerWheel timer, Callback action, float delay, float rate)
        {
            if (action == null)
            {
                throw new ArgumentNullException(nameof(action));
            }

            if (delay < 0)
            {
                delay = 0;
                Log.Warning("Timer delay cannot be negative, setting to 0");
            }
            
            return timer.AddTimerTask(delay, action, rate);
        }

        public bool RemoveTimer(TimerHandle handle)
        {
            var timer = timers[TimerScaledType];
            return RemoveTimerInternal(timer, handle);
        }

        public bool RemoveTimerUnscaled(TimerHandle handle)
        {
            var timer = timers[TimerUnscaledType];
            return RemoveTimerInternal(timer, handle);
        }
        
        private static bool RemoveTimerInternal(HierarchicalTimerWheel timer, TimerHandle handle)
        {
            if (!handle.isValid)
            {
                return false;
            }
            
            return timer.RemoveTimerTask(handle);
        }

        public override void Dispose()
        {
            for (var i = 0; i < timers.Length; i++)
            {
                var timer = timers[i];
                timer.Clear();
                timers[i] = null;
            }
            
            base.Dispose();
        }

#if UNITY_EDITOR
        public override void ToString(System.Text.StringBuilder builder)
        {
            builder.AppendLine("Timer Manager:");
            
            var timer = timers[TimerScaledType];
            builder.AppendFormat("Timer({0}):\n", timer.timerTasks.Count);
            foreach (var timerTask in timer.timerTasks.Values)
            {
                timerTask.ToString(builder);
            }
            
            timer = timers[TimerUnscaledType];
            builder.AppendFormat("\nUnscaled({0}):\n", timer.timerTasks.Count);
            foreach (var timerTask in timer.timerTasks.Values)
            {
                timerTask.ToString(builder);
            }
        }
#endif
    }
}