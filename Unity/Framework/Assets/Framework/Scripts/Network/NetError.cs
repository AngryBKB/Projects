namespace Framework.Network
{
    public static class NetError
    {
        public const int ERR_TCPAcceptError = 100001;
        public const int ERR_TCPSendError = 100002;
        public const int ERR_TCPReceiveError = 100003;
        public const int ERR_TCPReadError = 100004;
        public const int ERR_TCPConnectTimeout = 100005;

        public const int ERR_KCPReadError = 100104;

        public const int ERR_UDPSendError = 100202;
        public const int ERR_UDPReceiveError = 100203;
        public const int ERR_UDPReadError = 100204;
        
        public const int ERR_Login_AccountInvalid = 200001;
        public const int ERR_Login_TokenInvalid = 200002;
        public const int ERR_Reconnect_TokenInvalid = 200003;
        public const int ERR_Reconnect_TokenExpired = 200004;
        public const int ERR_Reconnect_TokenReplayed = 200005;
        public const int ERR_Reconnect_SessionExpired = 200006;
        public const int ERR_Reconnect_Kicked = 200007;

        public const int ERR_ENTERROOM_FAILED = 200010;
        public const int ERR_LEAVEROOM_FAILED = 200011;
        public const int ERR_ENTERGAME_FAILED = 200012;

        public const int ERR_ENTERLOBBY_FAILED = 300010;
        public const int ERR_LEAVELOBBY_FAILED = 300011;
    }
}