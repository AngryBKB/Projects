namespace Platformer
{
    public struct PendingValue<T>
    {
        public T value;
        public bool hasValue;

        public void Set(in T v)
        {
            value = v;
            hasValue = true;
        }
        
        public void Clear()
        {
            hasValue = false;
        }
    }
}