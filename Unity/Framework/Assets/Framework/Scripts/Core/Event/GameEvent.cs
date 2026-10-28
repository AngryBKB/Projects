using System;
using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;

namespace Framework.Core
{
    public class GameEvent
    {
        private static readonly object[] emptyArgs = Array.Empty<object>();

        private readonly Dictionary<Type, object> typedContainers = new Dictionary<Type, object>();

        public bool Add<T>(T key, EventDelegate onEvent) where T : struct, Enum
        {
            if (onEvent == null)
            {
                throw new ArgumentNullException(nameof(onEvent));
            }

            var containers = GetContainers<T>();
            var id = ToKey(key);
            if (!containers.TryGetValue(id, out var container))
            {
                container = new EventContainer();
                containers.Add(id, container);
            }

            return container.Add(onEvent);
        }

        public void Remove<T>(T key, EventDelegate onEvent) where T : struct, Enum
        {
            if (!TryGetContainers<T>(out var containers))
            {
                return;
            }

            var id = ToKey(key);
            if (!containers.TryGetValue(id, out var container))
            {
                return;
            }

            if (container.Remove(onEvent))
            {
                return;
            }

            containers.Remove(id);
        }

        public void Remove<T>(T key) where T : struct, Enum
        {
            if (TryGetContainers<T>(out var containers))
            {
                containers.Remove(ToKey(key));
            }
        }

        public void Dispatch<T>(T key) where T : struct, Enum
        {
            Dispatch(key, emptyArgs);
        }

        public void Dispatch<T>(T key, params object[] args) where T : struct, Enum
        {
            if (!TryGetContainers<T>(out var containers))
            {
                return;
            }

            if (containers.TryGetValue(ToKey(key), out var container))
            {
                container.Action(args);
            }
        }

        public void Clear()
        {
            typedContainers.Clear();
        }

        public void Dispose()
        {
            Clear();
        }

        private bool TryGetContainers<T>(out Dictionary<int, EventContainer> containers) where T : struct, Enum
        {
            if (typedContainers.TryGetValue(typeof(T), out var boxed))
            {
                containers = (Dictionary<int, EventContainer>)boxed;
                return true;
            }

            containers = null;
            return false;
        }

        private Dictionary<int, EventContainer> GetContainers<T>() where T : struct, Enum
        {
            if (TryGetContainers<T>(out var containers))
            {
                return containers;
            }

            containers = new Dictionary<int, EventContainer>();
            typedContainers.Add(typeof(T), containers);
            return containers;
        }

        private static int ToKey<T>(T key) where T : struct, Enum
        {
            switch (UnsafeUtility.SizeOf<T>())
            {
                case 1:
                    return UnsafeUtility.As<T, byte>(ref key);
                case 2:
                    return UnsafeUtility.As<T, ushort>(ref key);
                case 4:
                    return UnsafeUtility.As<T, int>(ref key);
                default:
                    throw new NotSupportedException(typeof(T).ToString());
            }
        }
    }
}
