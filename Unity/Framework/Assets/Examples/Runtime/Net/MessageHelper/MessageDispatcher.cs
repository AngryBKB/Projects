using System;
using System.Collections.Generic;
using Framework.Core;

namespace Examples
{
    public class MessageDispatcher : IMessageDispatcher
    {
        private static readonly Dictionary<Type, object> handlers = new Dictionary<Type, object>();

        public void Request(Session session, IRequest request)
        {
            var type = MessageTypeHelper.GetHandler(request.GetType());
            var ins = GetHandler<IRequestHandler>(type);
            if (ins != null)
            {
                ins.Run(session, request);
            }
        }
        
        public void Response(Session session, IResponse response)
        {
            var type = MessageTypeHelper.GetHandler(response.GetType());
            var ins = GetHandler<IResponseHandler>(type);
            if (ins != null)
            {
                ins.Run(session, response);
            }
        }

        public void Message(Session session, IMessage message)
        {
            var type = MessageTypeHelper.GetHandler(message.GetType());
            var ins = GetHandler<IMessageHandler>(type);
            if (ins != null)
            {
                ins.Run(session, message);
            }
        }

        private static T GetHandler<T>(Type type) where T : class
        {
            if (type == null)
            {
                return null;
            }
            
            if (handlers.TryGetValue(type, out var handler))
            {
                return handler as T;
            }

            handler = Activator.CreateInstance(type) as T;
            if (handler != null)
            {
                handlers.Add(type, handler);
            }

            return (T)handler;
        }
    }
}