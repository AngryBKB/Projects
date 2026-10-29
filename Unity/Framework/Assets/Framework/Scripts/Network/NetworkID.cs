using System.Threading;

namespace Framework.Network
{
    public static class NetworkID
    {
        private static int id;
        private static int idSafe;

        public static int Next()
        {
            var current = id;
            var next = unchecked(current + 1);
            if (next <= 0)
            {
                next = 1;
            }

            id = next;
            return next;
        }
        
        public static int NextSafe()
        {
            while (true)
            {
                var current = Volatile.Read(ref idSafe);
                var next = unchecked(current + 1);
                if (next <= 0)
                {
                    next = 1;
                }
                if (Interlocked.CompareExchange(ref idSafe, next, current) == current)
                {
                    return next;
                }
            }
        }
    }
}