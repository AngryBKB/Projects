namespace Framework.Core.Game
{
    /// <summary>
    /// SDKManager 内部持有的平台处理器。
    /// 只负责把消息发到对应平台，不处理回调匹配。
    /// </summary>
    internal abstract class SDKManagerHandler
    {
        public abstract bool SendMessage(SDKType type, string msg, int requestId);

        public virtual void Dispose()
        {
        }
    }
}
