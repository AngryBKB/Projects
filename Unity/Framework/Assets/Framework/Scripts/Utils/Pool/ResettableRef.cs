using System;

namespace Framework.Pool
{
    public class ResettableRef<T> : IDisposable where T : IResettable
    {
        public bool isUsing { get; internal set; }
        public readonly T value;
        
        public ResettableRef(T value)
        {
            this.value = value;
        }
        
        public void Dispose()
        {
            isUsing = false;
            value.Reset();
        }
    }
}