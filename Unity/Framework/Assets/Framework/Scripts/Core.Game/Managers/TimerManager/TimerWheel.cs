using System;
using System.Collections.Generic;
using Framework.Logger;
using Framework.Pool;

namespace Framework.Core.Game
{
    internal class TimerWheel
    {
        private readonly HierarchicalTimerWheel owner;
        private readonly int level;
        private int currentSlot;
        private readonly int slotCount;
        private List<TimerTask>[] slots;

        internal readonly int tickInterval;
        internal readonly int span;

        public TimerWheel(HierarchicalTimerWheel owner, int level, int slotCount, int tickInterval)
        {
            this.owner = owner;
            this.level = level;
            this.slotCount = slotCount;
            this.tickInterval = tickInterval;
            span = slotCount * tickInterval;

            slots = new List<TimerTask>[slotCount];
        }

        public void AddTask(TimerTask task, long delayTime)
        {
            if (slots == null)
            {
                return;
            }

            // currentSlot is the next slot to process.
            // L0 fires on the first tick whose time >= expire: (delayTime - 1) / tickInterval.
            // Higher wheels cascade one tick early so the remainder can fall to a lower wheel.
            long ticks;
            if (level == 0)
            {
                ticks = (delayTime - 1) / tickInterval;
            }
            else
            {
                ticks = delayTime / tickInterval - 1;
                if (ticks < 0)
                {
                    ticks = 0;
                }
            }

            var rounds = (int)(ticks / slotCount);
            var slotOffset = (int)(ticks % slotCount);
            var slotIndex = (currentSlot + slotOffset) % slotCount;

            var slot = slots[slotIndex];
            if (slot == null)
            {
                slot = ListPool.Get<TimerTask>();
                slots[slotIndex] = slot;
            }
            
            slot.Add(task);
            
            task.timerWheel = this;
            task.rounds = rounds;
            task.slotIndex = slotIndex;
        }

        public void RemoveTask(TimerTask task)
        {
            if (slots == null)
            {
                task.timerWheel = null;
                return;
            }

            var slot = slots[task.slotIndex];
            if (slot != null)
            {
                slot.Remove(task);
                CheckReleaseSlot(task.slotIndex, slot);
            }

            task.timerWheel = null;
        }
        
        public void Tick()
        {
            if (slots == null)
            {
                return;
            }

            var slotIndex = currentSlot;
            currentSlot = (currentSlot + 1) % slotCount;

            var slot = slots[slotIndex];
            List<TimerTask> expired = null;
            if (slot != null)
            {
                for (var i = slot.Count - 1; i >= 0; i--)
                {
                    var task = slot[i];
                    if (task.rounds > 0)
                    {
                        task.rounds -= 1;
                        continue;
                    }

                    slot.RemoveAt(i);
                    task.timerWheel = null;
                    if (expired == null)
                    {
                        expired = ListPool.Get<TimerTask>();
                    }

                    expired.Add(task);
                }
                
                CheckReleaseSlot(slotIndex, slot);
            }

            if (expired != null)
            {
                for (var i = 0; i < expired.Count; i++)
                {
                    try
                    {
                        owner.OnTaskExpired(level, expired[i]);
                    }
                    catch (Exception e)
                    {
                        // 单个任务回调异常只终止该任务（InvokeTask 的 finally 已完成其字典移除/
                        // 回池/重排），不影响同批其余任务、后续追帧与轮层级联
                        Log.Exception(e);
                    }
                }

                ListPool.Release(expired);
            }
            
            if (currentSlot == 0)
            {
                owner.OnWheelTickRound(level);
            }
        }

        private void CheckReleaseSlot(int index, List<TimerTask> slot)
        {
            if (slots == null)
            {
                return;
            }

            if (slot.Count == 0)
            {
                ListPool.Release(slot);
                slots[index] = null;
            }
        }

        public void Dispose()
        {
            if (slots == null)
            {
                return;
            }

            for (var i = 0; i < slotCount; i++)
            {
                var slot = slots[i];
                if (slot != null)
                {
                    ListPool.Release(slot);
                    slots[i] = null;
                }
            }

            slots = null;
        }
    }
}
