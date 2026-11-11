using System;

namespace Framework.Pool
{
    public class ReferenceRef<T> : IDisposable where T : IReference
    {
        public bool isUsing { get; internal set; }
        public readonly T value;
        
        public ReferenceRef(T value)
        {
            this.value = value;
        }
        
        public void Dispose()
        {
            isUsing = false;
            value.Clear();
        }
    }
}