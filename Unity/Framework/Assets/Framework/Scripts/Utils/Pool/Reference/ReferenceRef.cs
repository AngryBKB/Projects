using System;
using Framework.Logger;

namespace Framework.Pool
{
    public class ReferenceRef<T> : IDisposable where T : IReference
    {
        private int count;

        public bool isUsing
        {
            get
            {
                return count > 0;
            }
        }

        public readonly T value;
        
        public ReferenceRef(T value)
        {
            this.value = value;
        }

        public void Retain()
        {
            count += 1;
        }

        public void Release()
        {
            if (count == 0)
            {
                Log.ErrorFormat("release ref failed! refCount: {0} {1}!", count, typeof(T));
                return;
            }
            
            count -= 1;
            if (count == 0)
            {
                value.Clear();
            }
        }
        
        public void Dispose()
        {
            Release();
        }
    }
}