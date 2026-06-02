using System.Collections.Generic;

namespace Framework.Core.Game
{
    public readonly struct TimerHandle
    {
        public readonly int id;
        
        public static readonly TimerHandle empty = new TimerHandle(0);

        public bool isValid
        {
            get
            {
                return this != empty;
            }
        }

        public TimerHandle(int id)
        {
            this.id = id;
        }
        
        public override int GetHashCode()
        {
            return id;
        }
        
        public override bool Equals(object obj)
        {
            return obj is TimerHandle tag && Equals(tag);
        }
        
        public bool Equals(TimerHandle other)
        {
            return id == other.id;
        }
        
        public static bool operator ==(TimerHandle a, TimerHandle b)
        {
            return a.id == b.id;
        }
        
        public static bool operator !=(TimerHandle a, TimerHandle b)
        {
            return a.id != b.id;
        }

        public override string ToString()
        {
            return id.ToString();
        }

        public static readonly Comparer comparer = new Comparer();
        public class Comparer : IEqualityComparer<TimerHandle>
        {
            public bool Equals(TimerHandle x, TimerHandle y)
            {
                return x.Equals(y);
            }

            public int GetHashCode(TimerHandle gameplayTag)
            {
                return gameplayTag.GetHashCode();
            }
        }
    }
}