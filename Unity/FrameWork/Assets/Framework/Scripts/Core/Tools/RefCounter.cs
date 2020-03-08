using System;

namespace Framework.Core {
    internal interface IRefCounter {
        int refCount { get; }
    
        void Retain(int count = 1);
    
        bool Release();
    }

    internal abstract class RefCounter : ReusableClass, IRefCounter {
        public int refCount { get; protected set; }

        public virtual void Retain(int count = 1) {
            refCount += count;
        }
    
        public virtual bool Release() {
            if (refCount == 0) {
                Log.Error($"release ref failed! refCount: {refCount}!");
                return true;
            }

            --refCount;

            if (refCount == 0) {
                OnZeroRefCount();
                return true;
            }

            return false;
        }

        protected override void OnUnspawn() {
            refCount = 0;
        }

        protected virtual void OnZeroRefCount() {
        
        }
    }
    
    internal abstract class RefCounterWithEvent : RefCounter {
        public Callback<RefCounter> onRetain;
        public Callback<RefCounter> onRelease;
        public Callback<RefCounter> onRetainOneRefCount;
        public Callback<RefCounter> onReleaseZeroRefCount;

        public override void Retain(int count = 1) {
            base.Retain(count);
            onRetain.SafeInvoke(this);
            
            if (refCount == 1) {
                onRetainOneRefCount.SafeInvoke(this);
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
        
            onReleaseZeroRefCount.SafeInvoke(this);
            OnZeroRefCount();
            return true;
        }

        protected override void OnUnspawn() {
            base.OnUnspawn();

            onRetain = null;
            onRelease = null;
            onRetainOneRefCount = null;
            onReleaseZeroRefCount = null;
        }
    }
}