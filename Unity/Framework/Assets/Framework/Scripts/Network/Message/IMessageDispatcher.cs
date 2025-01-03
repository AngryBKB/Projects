using Framework.Core.Game;

namespace Framework.Network
{
    public interface IMessageDispatcher
    {
        void Request(Session session, ushort code, IRequest request);
        void Response(Session session, ushort code, IResponse response);
        void Message(Session session, ushort code, IMessage message);
    }
}