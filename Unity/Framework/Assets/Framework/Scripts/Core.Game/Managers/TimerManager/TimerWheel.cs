using System.Collections.Generic;
using Framework.Pool;

namespace Framework.Core.Game
{
    internal class TimerWheel
    {
        private readonly int level;
        private int currentSlot;
        private readonly int slotCount;
        internal readonly int tickInterval;
        private List<TimerTask>[] slots;

        public readonly int span;
        public event Callback<int> onTickRound;
        public event Callback<int, TimerTask> onTaskExpired;

        public TimerWheel(int level, int slotCount, int tickInterval)
        {
            this.level = level;
            this.slotCount = slotCount;
            this.tickInterval = tickInterval;
            span = slotCount * tickInterval;

            slots = new List<TimerTask>[slotCount];
        }

        public void AddTask(TimerTask task, long delayTime)
        {
            var rounds = (int)(delayTime / span);
            delayTime -= rounds * span;
            var slotOffset = (int)(delayTime / tickInterval);
            var slotIndex = (currentSlot + slotOffset) % slotCount;

            var slot = slots[slotIndex];
            if (slot == null)
            {
                slot = ListPool<TimerTask>.Get();
                slots[slotIndex] = slot;
            }
            
            slot.Add(task);
            
            task.timerWheel = this;
            task.rounds = rounds;
            task.slotIndex = slotIndex;
        }

        public void RemoveTask(TimerTask task)
        {
            var slot = slots[task.slotIndex];
            if (slot != null)
            {
                slot.Remove(task);
                CheckReleaseSlot(task.slotIndex, slot);
            }
        }
        
        public void Tick()
        {
            var slotIndex = currentSlot;
            currentSlot = (currentSlot + 1) % slotCount;

            var slot = slots[slotIndex];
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
                    onTaskExpired?.Invoke(level, task);
                }
                
                CheckReleaseSlot(slotIndex, slot);
            }
            
            if (currentSlot == 0)
            {
                onTickRound?.Invoke(level);
            }
        }

        private void CheckReleaseSlot(int index, List<TimerTask> slot)
        {
            if (slot.Count == 0)
            {
                ListPool<TimerTask>.Release(slot);
                slots[index] = null;
            }
        }
        
        public void Clear()
        {
            for (var i = 0; i < slotCount; i++)
            {
                var slot = slots[i];
                if (slot != null)
                {
                    ListPool<TimerTask>.Release(slot);
                    slots[i] = null;
                }
            }

            slots = null;
        }
    }
}