using System.Diagnostics;

namespace Framework.Network
{
    public static class TcpSettings
    {
        public static int ConnectTimeoutMs = 10000;

        public static bool IsConnectExpired(long startedMs, long nowMs, int timeoutMs)
        {
            return startedMs != 0 && timeoutMs > 0 && nowMs - startedMs >= timeoutMs;
        }

        public static long NowMs()
        {
            return Stopwatch.GetTimestamp() * 1000L / Stopwatch.Frequency;
        }
    }
}
