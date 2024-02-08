using System.Runtime.CompilerServices;

namespace Framework.GameplayAbilities
{
    public interface IScopeLockable
    {
        int scopeLockCount { get; set; }
        public void OnLocked();
        public void OnUnlocked();
    }

    public static class IScopeLockableEx
    {
        public static void IncrementLock(this IScopeLockable lockable)
        {
            lockable.scopeLockCount += 1;
            if (lockable.scopeLockCount == 1)
            {
                lockable.OnLocked();
            }
        }

        public static void DecrementLock(this IScopeLockable lockable)
        {
            lockable.scopeLockCount -= 1;
            if (lockable.scopeLockCount == 0)
            {
                lockable.OnUnlocked();
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        public static bool IsLocked(this IScopeLockable lockable)
        {
            return lockable.scopeLockCount > 0;
        }
    }
}