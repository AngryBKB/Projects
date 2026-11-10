using Framework.Core;
using Framework.Core.Game;

namespace Examples
{
    public class SessionComponent : SessionComponentBase
    {
        protected override void OnConnect()
        {
            GlobalEvent.Publish(new NetConnectEvent());
        }

        protected override void OnDisconnect()
        {
            GlobalEvent.Publish(new NetDisconnectEvent());
        }

        protected override void OnResponse(IResponse response)
        {
            GlobalEvent.Publish(new NetResponseEvent(response));
        }

        protected override void OnCall(IRequest request)
        {
            GlobalEvent.Publish(new NetCallEvent(request));
        }

        protected override void OnSend(IMessage message)
        {
            GlobalEvent.Publish(new NetSendEvent(message));
        }

        protected override bool AllowOutgoing(object message)
        {
            return ClientConnection.AllowOutgoing(entity, message);
        }
    }
}
