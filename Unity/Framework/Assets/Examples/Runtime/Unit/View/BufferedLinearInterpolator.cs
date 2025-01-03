using System.Collections.Generic;
using Framework.Logger;
using UnityEngine;

namespace Examples
{
    public abstract class BufferedLinearInterpolator<T> where T : struct
    {
        private BufferItem startInterpItem;
        private T currentInterpValue;
        private BufferItem endInterpItem;

        private int lifetimeConsumedCount;

        private readonly List<BufferItem> bufferItems = new List<BufferItem>(10);

        private struct BufferItem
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

        public void Update(float deltaTime, float renderTime, float serverTime)
        {
            TryConsumeFromBuffer(renderTime, serverTime);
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

                var target = Interpolate(startInterpItem.item, endInterpItem.item, t);
                currentInterpValue = Interpolate(currentInterpValue, target, deltaTime / 0.1f);

                if (startInterpItem.item is Vector3)
                {
                    Log.Error("{0}:{1}, {2}, {3}, {4}, {5}, {6}", "UpdateInterpolate", renderTime, startInterpItem, endInterpItem, currentInterpValue, target, t);
                }
            }
        }

        private void TryConsumeFromBuffer(float renderTime, float serverTime)
        {
            if (renderTime < endInterpItem.time)
            {
                return;
            }

            var consumedCount = 0;
            BufferItem? itemToInterpolateTo = null;

            startInterpItem = endInterpItem;
            for (var i = bufferItems.Count - 1; i >= 0; i--)
            {
                var buffer = bufferItems[i];
                if (buffer.time > renderTime)
                {
                    if (!itemToInterpolateTo.HasValue || buffer.time < itemToInterpolateTo.Value.time)
                    {
                        itemToInterpolateTo = buffer;
                    }
                }
                else
                {
                    bufferItems.RemoveAt(i);
                    consumedCount += 1;
                }
            }

            if (itemToInterpolateTo.HasValue)
            {
                endInterpItem = itemToInterpolateTo.Value;
            }

            lifetimeConsumedCount += consumedCount;
        }

        public void AddBuffer(in T item, float time)
        {
            if (time > endInterpItem.time || lifetimeConsumedCount == 0)
            {
                var buffItem = new BufferItem(in item, time);
                bufferItems.Add(buffItem);
            }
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
        }

        public void ResetTo(T targetValue, float serverTime)
        {
            currentInterpValue = targetValue;
            startInterpItem = new BufferItem(targetValue, 0);
            endInterpItem = new BufferItem(targetValue, 0);

            bufferItems.Clear();
            lifetimeConsumedCount = 1;
            Update(0, serverTime, serverTime);
        }

        protected abstract T Interpolate(T start, T end, float t);
    }

    public class BufferedLinearInterpolatorVector3 : BufferedLinearInterpolator<Vector3>
    {
        protected override Vector3 Interpolate(Vector3 start, Vector3 end, float t)
        {
            return Vector3.Lerp(start, end, t);
        }
    }

    public class BufferedLinearInterpolatorQuaternion : BufferedLinearInterpolator<Quaternion>
    {
        protected override Quaternion Interpolate(Quaternion start, Quaternion end, float t)
        {
            return Quaternion.Lerp(start, end, t);
        }
    }
}