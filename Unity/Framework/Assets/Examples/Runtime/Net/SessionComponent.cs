using Framework.Core;
using Framework.Core.Game;

namespace Examples
{
    public class SessionComponent : SessionComponentBase
    {
        protected override void OnConnect()
        {
            GameApplication.events.Dispatch(NetEventType.OnNetConnect);
        }

        protected override void OnDisconnect()
        {
            GameApplication.events.Dispatch(NetEventType.OnNetDisconnect);
        }

        protected override void OnResponse(IResponse response)
        {
            GameApplication.events.Dispatch(NetEventType.OnNetResponse, response);
        }

        protected override void OnCall(IRequest request)
        {
            GameApplication.events.Dispatch(NetEventType.OnNetCall, request);
        }

        protected override void OnSend(IMessage message)
        {
            GameApplication.events.Dispatch(NetEventType.OnNetSend);
        }

        protected override bool AllowOutgoing(object message)
        {
            return ClientConnection.AllowOutgoing(entity, message);
        }
    }
}
