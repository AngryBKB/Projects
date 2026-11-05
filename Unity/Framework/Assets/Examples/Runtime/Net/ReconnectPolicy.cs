using Framework.Network;

namespace Examples
{
    public enum ConnectionState
    {
        Disconnected,
        Connecting,
        Connected,
        Reconnecting,
        Authenticating,
        Restoring,
        Failed,
        Kicked,
        SessionExpired
    }

    public static class ReconnectPolicy
    {
        public const float TotalSeconds = 120f;
        public const float JitterRatio = 0.2f;
        public const float RequestTimeoutSeconds = 10f;

        private static readonly float[] baseDelays = { 1f, 2f, 4f, 8f, 10f, 15f };

        public static float DelaySeconds(int attemptIndex, float jitter01)
        {
            if (attemptIndex < 0)
            {
                attemptIndex = 0;
            }

            var index = attemptIndex;
            if (index >= baseDelays.Length)
            {
                index = baseDelays.Length - 1;
            }

            var jitter = jitter01;
            if (jitter < 0f)
            {
                jitter = 0f;
            }
            else if (jitter > 1f)
            {
                jitter = 1f;
            }

            return baseDelays[index] * (1f + JitterRatio * jitter);
        }

        public static bool IsKickedError(int error)
        {
            return error == NetError.ERR_Reconnect_Kicked;
        }

        public static bool IsTerminalReconnectError(int error)
        {
            return error == NetError.ERR_Reconnect_TokenInvalid
                || error == NetError.ERR_Reconnect_TokenExpired
                || error == NetError.ERR_Reconnect_TokenReplayed
                || error == NetError.ERR_Reconnect_SessionExpired
                || error == NetError.ERR_Reconnect_Kicked;
        }

        public static bool CanTransition(ConnectionState from, ConnectionState to)
        {
            if (from == to)
            {
                return false;
            }

            if (to == ConnectionState.Failed || to == ConnectionState.Kicked || to == ConnectionState.SessionExpired)
            {
                return from == ConnectionState.Connecting
                    || from == ConnectionState.Connected
                    || from == ConnectionState.Reconnecting
                    || from == ConnectionState.Authenticating
                    || from == ConnectionState.Restoring;
            }

            switch (from)
            {
                case ConnectionState.Disconnected:
                    return to == ConnectionState.Connecting;
                case ConnectionState.Connecting:
                    return to == ConnectionState.Connected || to == ConnectionState.Disconnected;
                case ConnectionState.Connected:
                    return to == ConnectionState.Reconnecting || to == ConnectionState.Disconnected;
                case ConnectionState.Reconnecting:
                    return to == ConnectionState.Authenticating;
                case ConnectionState.Authenticating:
                    return to == ConnectionState.Restoring || to == ConnectionState.Reconnecting;
                case ConnectionState.Restoring:
                    return to == ConnectionState.Connected;
                case ConnectionState.Failed:
                case ConnectionState.Kicked:
                case ConnectionState.SessionExpired:
                    return to == ConnectionState.Disconnected;
                default:
                    return false;
            }
        }
    }
}
