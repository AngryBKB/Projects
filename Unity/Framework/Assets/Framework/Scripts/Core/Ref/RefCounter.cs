using System;
using Framework.Logger;

namespace Framework.Core
{
    public interface IRefCounter
    {
        int refCount { get; }

        void Retain(int count = 1);

        bool Release();
    }

    public abstract class RefCounter : IRefCounter, IDisposable
    {
        public int refCount { get; protected set; }

        public bool hasRef
        {
            get
            {
                return refCount > 0;
            }
        }

        public virtual bool inUse
        {
            get { return refCount > 0; }
        }

        public virtual void Retain(int count = 1)
        {
            var temp = refCount;
            refCount += count;

            if (temp == 0 && refCount >= 1)
            {
                OnRetainOneRef();
            }
        }

        public virtual bool Release()
        {
            if (refCount == 0)
            {
                Log.ErrorFormat("release ref failed! refCount: {0}!", refCount);
                return true;
            }

            if (--refCount == 0)
            {
                OnReleaseZeroRef();
                return true;
            }

            return false;
        }

        protected virtual void OnRetainOneRef()
        {
        }

        protected virtual void OnReleaseZeroRef()
        {
        }

        public virtual void Dispose()
        {
        }
    }
}