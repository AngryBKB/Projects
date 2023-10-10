using Framework.Core;

namespace Examples
{
    public interface IRequestHandler
    {
        void Run(Session session, IRequest request);
    }

    public interface IResponseHandler
    {
        void Run(Session session, IResponse response);
    }

    public interface IMessageHandler
    {
        void Run(Session session, IMessage message);
    }
}