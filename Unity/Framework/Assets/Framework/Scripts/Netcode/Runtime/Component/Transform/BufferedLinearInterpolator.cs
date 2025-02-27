using System.Collections.Generic;
using Framework.Logger;
using UnityEngine;

namespace Framework.Netcode
{
    public abstract class BufferedLinearInterpolator<T> where T : struct
    {
        private BufferItem startInterpItem;
        private T currentInterpValue;
        private BufferItem endInterpItem;

        private int lifetimeConsumedCount;
        private readonly List<BufferItem> bufferItems = new List<BufferItem>(10);

        private readonly struct BufferItem
        {
            public readonly T item;
            public readonly float time;

            public BufferItem(in T item, float time)
            {
                this.item = item;
                this.time = time;
            }

            public override string ToString()
            {
                return string.Format("{0},{1}", item, time);
            }
        }

        public void Update(float deltaTime, float renderTime)
        {
            TryConsumeFromBuffer(renderTime);
            if (lifetimeConsumedCount > 0)
            {
                float t;
                var range = endInterpItem.time - startInterpItem.time;
                if (range > 0)
                {
                    t = (renderTime - startInterpItem.time) / range;
                }
                else
                {
                    t = 1;
                }

                var target = Interpolate(in startInterpItem.item, in endInterpItem.item, t);
                currentInterpValue = Interpolate(in currentInterpValue, in target, deltaTime / 0.1f);

                // if (startInterpItem.item is MoveSyncState)
                // {
                //     Log.ErrorFormat("{0}:{1}, {2}, {3}, {4}, {5}, {6}", "UpdateInterpolate", renderTime, startInterpItem, endInterpItem, currentInterpValue, target, t);
                // }
            }
        }

        private void TryConsumeFromBuffer(float renderTime)
        {
            if (renderTime < endInterpItem.time)
            {
                return;
            }
            
            var count = bufferItems.Count;
            if (count == 0)
            {
                return;
            }
            
            var i = 0;
            for (; i < count; i++)
            {
                var buffer = bufferItems[i];
                if (buffer.time > renderTime)
                {
                    break;
                }
            }

            if (i == count)
            {
                i = count - 1;
            }
            
            endInterpItem = bufferItems[i];

            if (i > 0)
            {
                startInterpItem = bufferItems[i - 1];
                
                lifetimeConsumedCount += i;
                bufferItems.RemoveRange(0, i);
            }
            else
            {
                startInterpItem = bufferItems[0];
            }
        }

        public void AddBuffer(in T item, float time)
        {
            if (time > endInterpItem.time || lifetimeConsumedCount == 0)
            {
                AddBufferInternal(in item, time);
            }
        }

        private void AddBufferInternal(in T item, float time)
        {
            var buffItem = new BufferItem(in item, time);
            bufferItems.Add(buffItem);
        }

        public T GetInterpolatedValue()
        {
            return currentInterpValue;
        }

        public void Clear()
        {
            bufferItems.Clear();
            startInterpItem = default;
            endInterpItem = default;
            currentInterpValue = default;
            lifetimeConsumedCount = 0;
        }

        public void ResetTo(T targetValue, float serverTime)
        {
            currentInterpValue = targetValue;
            startInterpItem = new BufferItem(targetValue, serverTime);
            endInterpItem = new BufferItem(targetValue, serverTime);

            bufferItems.Clear();
            AddBufferInternal(in targetValue, serverTime);
            
            lifetimeConsumedCount = 1;
            Update(0, serverTime);
        }

        protected abstract T Interpolate(in T start, in T end, float t);
    }

    public class BufferedLinearInterpolatorVector3 : BufferedLinearInterpolator<Vector3>
    {
        protected override Vector3 Interpolate(in Vector3 start, in Vector3 end, float t)
        {
            return Vector3.Lerp(start, end, t);
        }
    }

    public class BufferedLinearInterpolatorQuaternion : BufferedLinearInterpolator<Quaternion>
    {
        protected override Quaternion Interpolate(in Quaternion start, in Quaternion end, float t)
        {
            return Quaternion.Lerp(start, end, t);
        }
    }

    public class BufferedLinearInterpolatorState : BufferedLinearInterpolator<MoveSyncState>
    {
        protected override MoveSyncState Interpolate(in MoveSyncState start, in MoveSyncState end, float t)
        {
            return MoveSyncState.Lerp(in start, in end, t);
        }
    }
}