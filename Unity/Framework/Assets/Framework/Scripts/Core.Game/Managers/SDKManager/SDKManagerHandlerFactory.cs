namespace Framework.Core.Game
{
    internal static class SDKManagerHandlerFactory
    {
        public static SDKManagerHandler Create()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            return new AndroidSDKHandler();
#else
            return new EmptySDKHandler();
#endif
        }
    }
}
