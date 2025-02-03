using System.Threading;

namespace Framework.Network
{
    public static class NetworkID
    {
        private static int id = 0;
        private static int idSafe = 0;

        public static int Next()
        {
            id += 1;
            return id;
        }
        
        public static int NextSafe()
        {
            return Interlocked.Add(ref idSafe, 1);
        }
    }
}