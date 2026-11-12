using System;

namespace Framework.Pool
{
    public struct ReferenceScope<T> : IDisposable where T : class, IReference, new()
    {
        private T reference;

        public T GetReference()
        {
            return reference;
        }
        
        public ReferenceScope(T reference)
        {
            this.reference = reference;
        }
        
        public void Dispose()
        {
            if (reference != null)
            {
                ReferencePool.Release(reference);
                reference = null;
            }
        }
    }
}