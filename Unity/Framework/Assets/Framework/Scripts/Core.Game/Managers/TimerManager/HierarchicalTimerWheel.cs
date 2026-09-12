using System;
using System.Collections.Generic;

namespace Framework.Core.Game
{
    public class HierarchicalTimerWheel
    {
        private readonly List<TimerWheel> timerWheels = new List<TimerWheel>();
        internal readonly Dictionary<TimerHandle, TimerTask> timerTasks = new Dictionary<TimerHandle, TimerTask>(TimerHandle.comparer);
        private readonly ITimeProvider timeProvider;
        private readonly List<TimerTask> pendingRelease = new List<TimerTask>();
        private static uint generateTaskId;
        private long lastUpdateTime;
        private int busyCount;
        
        public HierarchicalTimerWheel(ITimeProvider timeProvider, List<TimerWheelLevel> timerWheelLevels)
        {
            this.timeProvider = timeProvider;
            lastUpdateTime = SecondsToMillisecond(timeProvider.time);
            
            for (var i = 0; i < timerWheelLevels.Count; i++)
            {
                var timerWheelLevel = timerWheelLevels[i];
                var timerWheel = new TimerWheel(this, i, timerWheelLevel.slotCount, timerWheelLevel.tickInterval);
                timerWheels.Add(timerWheel);
            }
        }

        public TimerHandle AddTimerTask(float delay, Callback action, float rate = 0)
        {
            if (timerWheels.Count == 0)
            {
                return TimerHandle.empty;
            }

            if (action == null)
            {
                throw new ArgumentNullException(nameof(action));
            }

            generateTaskId += 1;
            var task = TimerTaskPool.Get();
            task.handle = new TimerHandle(generateTaskId);
            task.action = action;
            task.delay = SecondsToMillisecond(delay);
            task.rate = SecondsToMillisecond(rate);
            task.expireTime = SecondsToMillisecond(timeProvider.time) + task.delay;

            timerTasks.Add(task.handle, task);
            AddTaskToWheel(task);
            return task.handle;
        }
        
        public bool RemoveTimerTask(TimerHandle handle)
        {
            if (timerTasks.TryGetValue(handle, out var task))
            {
                if (task.timerWheel != null)
                {
                    task.timerWheel.RemoveTask(task);
                }
                
                timerTasks.Remove(handle);
                ReleaseTask(task);
                return true;
            }

            return false;
        }

        private void AddTaskToWheel(TimerTask task)
        {
            if (timerWheels.Count == 0 || !task.handle.isValid)
            {
                return;
            }

            var delayTime = task.expireTime - lastUpdateTime;
            if (delayTime <= 0)
            {
                if (busyCount > 0 && task.rate > 0)
                {
                    delayTime = 1;
                }
                else
                {
                    InvokeTask(task);
                    return;
                }
            }
            
            var level = 0;
            var maxLevel = timerWheels.Count - 1;
            while (level < maxLevel && delayTime > timerWheels[level].span)
            {
                level += 1;
            }

            timerWheels[level].AddTask(task, delayTime);
        }

        internal void OnTaskExpired(int level, TimerTask task)
        {
            if (!timerTasks.ContainsKey(task.handle))
            {
                return;
            }

            if (level == 0)
            {
                InvokeTask(task);
            }
            else
            {
                AddTaskToWheel(task);
            }
        }

        private void InvokeTask(TimerTask task)
        {
            var handle = task.handle;
            var rate = task.rate;
            var action = task.action;

            if (rate <= 0)
            {
                timerTasks.Remove(handle);
            }

            busyCount += 1;
            try
            {
                action();
            }
            finally
            {
                try
                {
                    if (rate > 0)
                    {
                        if (timerTasks.ContainsKey(handle))
                        {
                            ScheduleNextRepeat(task);
                            AddTaskToWheel(task);
                        }
                    }
                    else
                    {
                        ReleaseTask(task);
                    }
                }
                finally
                {
                    busyCount -= 1;
                    FlushPendingRelease();
                }
            }
        }

        private void ScheduleNextRepeat(TimerTask task)
        {
            task.expireTime += task.rate;
            if (task.expireTime > lastUpdateTime)
            {
                return;
            }

            task.expireTime = SecondsToMillisecond(timeProvider.time) + task.rate;
            if (task.expireTime > lastUpdateTime)
            {
                return;
            }

            task.expireTime = lastUpdateTime + timerWheels[0].tickInterval;
        }

        private void ReleaseTask(TimerTask task)
        {
            if (busyCount > 0)
            {
                pendingRelease.Add(task);
                return;
            }

            TimerTaskPool.Release(task);
        }

        private void FlushPendingRelease()
        {
            if (busyCount > 0 || pendingRelease.Count == 0)
            {
                return;
            }

            for (var i = 0; i < pendingRelease.Count; i++)
            {
                TimerTaskPool.Release(pendingRelease[i]);
            }

            pendingRelease.Clear();
        }
        
        public void Update()
        {
            if (timerWheels.Count == 0)
            {
                return;
            }

            var time = SecondsToMillisecond(timeProvider.time);
            var timerWheel = timerWheels[0];
            busyCount += 1;
            try
            {
                while (timerWheels.Count > 0 && time - lastUpdateTime >= timerWheel.tickInterval)
                {
                    lastUpdateTime += timerWheel.tickInterval;
                    timerWheel.Tick();
                }
            }
            finally
            {
                busyCount -= 1;
                FlushPendingRelease();
            }
        }

        internal void OnWheelTickRound(int level)
        {
            var nextLevel = level + 1;
            if (nextLevel >= timerWheels.Count)
            {
                return;
            }
            
            var timerWheel = timerWheels[nextLevel];
            timerWheel.Tick();
        }

        private static long SecondsToMillisecond(float seconds)
        {
            return SecondsToMillisecond((double)seconds);
        }
        
        private static long SecondsToMillisecond(double seconds)
        {
            if (seconds <= 0)
            {
                return 0;
            }

            return (long)Math.Round(seconds * 1000.0);
        }

        public void Dispose()
        {
            if (timerWheels.Count == 0)
            {
                return;
            }

            foreach (var timerWheel in timerWheels)
            {
                timerWheel.Dispose();
            }
            
            foreach (var task in timerTasks.Values)
            {
                ReleaseTask(task);
            }
            
            timerTasks.Clear();
            FlushPendingRelease();
            timerWheels.Clear();
        }
    }
}
