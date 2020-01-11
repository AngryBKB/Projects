using System;

namespace Framework.Core {
    internal interface IRefCounter {
        int refCount { get; }
    
        void Retain(int count = 1);
    
        bool Release();
    }

    internal abstract class RefCounter : ReusableClass, IRefCounter {
        public int refCount { get; private set; }
    
        public void Retain(int count = 1) {
            refCount += count;
        }
    
        public bool Release() {
            if (refCount == 0) {
                throw new Exception($"release ref failed! refCount: {refCount}!");
            }

            refCount--;
            if (refCount == 0) {
                OnZeroReference();
                return true;
            }

            return false;
        }

        protected override void OnUnspawn() {
            refCount = 0;
        }

        protected virtual void OnZeroReference() {
        
        }
    }
}