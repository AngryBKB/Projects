using System;
using System.Collections.Generic;

namespace Framework.Core.Game
{
    public class HierarchicalTimerWheel
    {
        private readonly List<TimerWheel> timerWheels = new List<TimerWheel>();
        internal readonly Dictionary<TimerHandle, TimerTask> timerTasks = new Dictionary<TimerHandle, TimerTask>(TimerHandle.comparer);
        private readonly ITimeProvider timeProvider;
        private static int generateTaskId;
        private int lastUpdateTime;
        
        public HierarchicalTimerWheel(ITimeProvider timeProvider, List<TimerWheelLevel> timerWheelLevels)
        {
            this.timeProvider = timeProvider;
            lastUpdateTime = (int)(timeProvider.time * 1000);
            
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
                
                TimerTaskPool.Release(task);
                timerTasks.Remove(handle);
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

            var delayTime = (int)(task.expireTime * 1000) - lastUpdateTime;
            if (delayTime <= 0)
            {
                InvokeTask(task);
                return;
            }
            
            var level = 0;
            var maxLevel = timerWheels.Count - 1;
            while(level < maxLevel)
            {
                var timerWheel = timerWheels[level];
                if (delayTime < timerWheel.span)
                {
                    break;
                }

                delayTime -= timerWheel.span;
                level += 1;
            }

            timerWheels[level].AddTask(task, delayTime);
        }

        private void OnTaskExpired(int level, TimerTask task)
        {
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
            task.action();
            if (task.rate > 0)
            {
                task.expireTime += task.rate;
                AddTaskToWheel(task);
            }
            else
            {
                TimerTaskPool.Release(task);
            }
        }
        
        public void Update()
        {
            var time = (int)(timeProvider.time * 1000);
            var timerWheel = timerWheels[0];
            while (time - lastUpdateTime >= timerWheel.tickInterval)
            {
                lastUpdateTime += timerWheel.tickInterval;
                timerWheel.Tick();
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
        }
    }
}