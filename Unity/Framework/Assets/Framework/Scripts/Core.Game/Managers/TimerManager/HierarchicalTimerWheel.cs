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
        private static int generateTaskId;
        private long lastUpdateTime;
        private int busyCount;
        
        public HierarchicalTimerWheel(ITimeProvider timeProvider, List<TimerWheelLevel> timerWheelLevels)
        {
            this.timeProvider = timeProvider;
            lastUpdateTime = ToMillisecond(timeProvider.time);
            
            for (var i = 0; i < timerWheelLevels.Count; i++)
            {
                var timerWheelLevel = timerWheelLevels[i];
                var timerWheel = new TimerWheel(i, timerWheelLevel.slotCount, timerWheelLevel.tickInterval);
                timerWheel.onTickRound += OnWheelTickRound;
                timerWheel.onTaskExpired += OnTaskExpired;
                timerWheels.Add(timerWheel);
            }
        }
        
        public TimerHandle AddTimerTask(float delay, Callback action, float rate = 0)
        {
            if (action == null)
            {
                throw new ArgumentNullException(nameof(action));
            }

            generateTaskId += 1;
            var task = TimerTaskPool.Get();
            task.handle = new TimerHandle(generateTaskId);
            task.action = action;
            task.delay = delay;
            task.rate = rate;
            task.expireTime = timeProvider.time + delay;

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
            if (!task.handle.isValid)
            {
                return;
            }

            var delayTime = ToMillisecond(task.expireTime) - lastUpdateTime;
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

        private void OnTaskExpired(int level, TimerTask task)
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

                if (rate > 0)
                {
                    if (!timerTasks.ContainsKey(handle))
                    {
                        return;
                    }

                    ScheduleNextRepeat(task);
                    AddTaskToWheel(task);
                }
            }
            finally
            {
                busyCount -= 1;
                if (rate <= 0)
                {
                    ReleaseTask(task);
                }

                FlushPendingRelease();
            }
        }

        private void ScheduleNextRepeat(TimerTask task)
        {
            task.expireTime += task.rate;
            if (ToMillisecond(task.expireTime) > lastUpdateTime)
            {
                return;
            }

            task.expireTime = timeProvider.time + task.rate;
            if (ToMillisecond(task.expireTime) > lastUpdateTime)
            {
                return;
            }

            task.expireTime = (lastUpdateTime + timerWheels[0].tickInterval) / 1000.0;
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
            var time = ToMillisecond(timeProvider.time);
            var timerWheel = timerWheels[0];
            busyCount += 1;
            try
            {
                while (time - lastUpdateTime >= timerWheel.tickInterval)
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

        private void OnWheelTickRound(int level)
        {
            var nextLevel = level + 1;
            if (nextLevel >= timerWheels.Count)
            {
                return;
            }
            
            var timerWheel = timerWheels[nextLevel];
            timerWheel.Tick();
        }

        private static long ToMillisecond(double time)
        {
            return (long)(time * 1000);
        }
        
        public void Clear()
        {
            foreach (var timerWheel in timerWheels)
            {
                timerWheel.Clear();
            }
            
            timerWheels.Clear();
            
            foreach (var task in timerTasks.Values)
            {
                TimerTaskPool.Release(task);
            }
            
            timerTasks.Clear();

            for (var i = 0; i < pendingRelease.Count; i++)
            {
                TimerTaskPool.Release(pendingRelease[i]);
            }

            pendingRelease.Clear();
        }
    }
}
