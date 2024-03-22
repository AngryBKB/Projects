using System;

namespace Framework.Gameplay
{
    public readonly struct ScopeLocker : IDisposable
    {
        private readonly IScopeLockable lockable;

        public ScopeLocker(IScopeLockable lockable)
        {
            this.lockable = lockable;
            lockable.IncrementLock();
        }

        public void Dispose()
        {
            lockable.DecrementLock();
        }
    }
}