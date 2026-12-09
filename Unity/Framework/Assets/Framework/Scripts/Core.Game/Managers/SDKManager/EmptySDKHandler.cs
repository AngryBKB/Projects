using Framework.Logger;

namespace Framework.Core.Game
{
    internal sealed class EmptySDKHandler : SDKManagerHandler
    {
        public override bool SendMessage(SDKType type, string msg, int requestId)
        {
            Log.DebugFormat("[SDKManager] current platform does not support SDK, type: {0}, msg: {1}", type, msg);
            return false;
        }
    }
}
