using System.Threading;

namespace Framework.Core
{
    public static class NetworkID
    {
        private static int id = int.MinValue;
        private static int idSafe = int.MinValue;

        public static int GenerateID()
        {
            id += 1;
            return id;
        }
        
        public static int GenerateIDSafe()
        {
            return Interlocked.Add(ref idSafe, 1);
        }
    }
}