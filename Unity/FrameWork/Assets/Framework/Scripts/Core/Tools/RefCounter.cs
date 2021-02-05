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

        public virtual void Retain(int count = 1)
        {
            var temp = refCount;
            refCount += count;

            if (temp == 0 && refCount >= 1)
            {
                OnRetainOneRef();
            }
        }
    
        public virtual bool Release() {
            if (refCount == 0) {
                Log.Error($"release ref failed! refCount: {refCount}!");
                return true;
            }
            
            if (--refCount == 0) {
                OnReleaseZeroRef();
                return true;
            }

            return false;
        }

        protected virtual void OnRetainOneRef()
        {
            
        }
        
        protected virtual void OnReleaseZeroRef() {
        
        }

        public virtual void Dispose() {
            
        }
    }
    
//    public abstract class RefCounterWithEvent : RefCounter {
//        public Callback<RefCounterWithEvent> onRetain;
//        public Callback<RefCounterWithEvent> onRelease;
//        private Callback<RefCounterWithEvent> onRetainOneRef;
//        private Callback<RefCounterWithEvent> onReleaseZeroRef;
//
//        public override void Retain(int count = 1)
//        {
//            base.Retain(count);
//            onRetain(this);
//        }
//
//        protected override void OnRetainOneRef()
//        {
//            base.OnRetainOneRef();
//            onRetainOneRef(this);
//        }
//
//        public override bool Release()
//        {
//            onRelease(this);
//            return base.Release();
//        }
//
//        protected override void OnReleaseZeroRef()
//        {
//            base.OnReleaseZeroRef();
//            onReleaseZeroRef(this);
//        }
//
//        public override void Dispose() {
//            onRetain = null;
//            onRelease = null;
//            onRetainOneRef = null;
//            onReleaseZeroRef = null;
//            
//            base.Dispose();
//        }
//    }
}