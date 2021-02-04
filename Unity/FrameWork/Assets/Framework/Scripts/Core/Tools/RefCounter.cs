using System;

namespace Framework.Core {
    public interface IRefCounter {
        int refCount { get; }
    
        void Retain(int count = 1);
    
        bool Release();
    }

    public abstract class RefCounter : IRefCounter, IDisposable {
        public int refCount { get; protected set; }

        public virtual bool inUse {
            get { return refCount > 0; }
        }

        public virtual void Retain(int count = 1) {
            refCount += count;
        }
    
        public virtual bool Release() {
            if (refCount == 0) {
                Log.Error($"release ref failed! refCount: {refCount}!");
                return true;
            }
            
            if (--refCount == 0) {
                OnZeroRefCount();
                return true;
            }

            return false;
        }
        
        protected virtual void OnZeroRefCount() {
        
        }

        public virtual void Dispose() {
            
        }
    }
    
    public abstract class RefCounterWithEvent : RefCounter {
        public Callback<RefCounter> onRetain;
        public Callback<RefCounter> onRelease;
        private Callback<RefCounter> onRetainOneRef;
        private Callback<RefCounter> onReleaseZeroRef;

        public override void Retain(int count = 1) {
            base.Retain(count);
            onRetain.SafeInvoke(this);
            
            if (refCount == 1) {
                onRetainOneRef.SafeInvoke(this);
            }
        }

        public override bool Release() {
            if (refCount == 0) {
                Log.Error("refCount == 0, can't release!");
                return true;
            }

            --refCount;
            onRelease.SafeInvoke(this);

            if (refCount > 0) {
                return false;
            }
        
            onReleaseZeroRef.SafeInvoke(this);
            OnZeroRefCount();
            return true;
        }
        
        public override void Dispose() {
            onRetain = null;
            onRelease = null;
            onRetainOneRef = null;
            onReleaseZeroRef = null;
            
            base.Dispose();
        }
    }
}