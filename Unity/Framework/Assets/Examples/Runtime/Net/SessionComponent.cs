using Framework.Core;
using Framework.Core.Game;

namespace Examples
{
    public class SessionComponent : SessionComponentBase
    {
        protected override void OnConnect()
        {
            GameApplication.eventBus.Publish(new NetConnectEvent());
        }

        protected override void OnDisconnect()
        {
            GameApplication.eventBus.Publish(new NetDisconnectEvent());
        }

        protected override void OnResponse(IResponse response)
        {
            GameApplication.eventBus.Publish(new NetResponseEvent(response));
        }

        protected override void OnCall(IRequest request)
        {
            GameApplication.eventBus.Publish(new NetCallEvent(request));
        }

        protected override void OnSend(IMessage message)
        {
            GameApplication.eventBus.Publish(new NetSendEvent(message));
        }

        protected override bool AllowOutgoing(object message)
        {
            return ClientConnection.AllowOutgoing(entity, message);
        }
    }
}
