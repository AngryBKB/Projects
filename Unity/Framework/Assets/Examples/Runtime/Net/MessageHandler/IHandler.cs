using System;
using Framework.Core.Game;
using Framework.Network;

namespace Examples
{
    public interface IRequestHandler
    {
        void Run(Session session, ushort code, IRequest request);
    }

    public abstract class RequestHandler<T> : IRequestHandler where T : IRequest
    {
        public void Run(Session session, ushort code, IRequest request)
        {
            Run(session, (T)request);
        }

        protected virtual void Run(Session session, T request)
        {
            throw new NotImplementedException();
        }
    }

    public abstract class RequestHandler<T1, T2> : IRequestHandler where T1 : IRequest where T2 : IResponse, new()
    {
        public void Run(Session session, ushort code, IRequest request)
        {
            var response = new T2();
            response.rpcId = request.rpcId;
            Run(session, (T1)request, response);
        }

        protected virtual void Run(Session session, T1 request, T2 response)
        {
            throw new NotImplementedException();
        }
    }

    public interface IResponseHandler
    {
        void Run(Session session, ushort code, IResponse response);
    }

    public abstract class ResponseHandler<T> : IResponseHandler where T : IResponse
    {
        public void Run(Session session, ushort code, IResponse response)
        {
            Run(session, (T)response);
        }

        protected virtual void Run(Session session, T response)
        {
            throw new NotImplementedException();
        }
    }

    public interface IMessageHandler
    {
        void Run(Session session, ushort code, IMessage message);
    }

    public abstract class MessageHandler<T> : IMessageHandler where T : IMessage
    {
        public void Run(Session session, ushort code, IMessage message)
        {
            Run(session, (T)message);
        }

        protected virtual void Run(Session session, T message)
        {
            throw new NotImplementedException();
        }
    }
}