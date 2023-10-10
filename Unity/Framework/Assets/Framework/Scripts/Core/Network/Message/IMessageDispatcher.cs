namespace Framework.Core
{
    public interface IMessageDispatcher
    {
        void Request(Session session, IRequest request);
        void Response(Session session, IResponse response);
        void Message(Session session, IMessage message);
    }
}