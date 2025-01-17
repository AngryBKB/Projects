using System;
using System.Collections.Generic;
using Framework.Core.Game;
using Framework.Network;

namespace Examples
{
    public class MessageDispatcher : IMessageDispatcher
    {
        private static readonly Dictionary<Type, object> handlers = new Dictionary<Type, object>();

        public void Request(Session session, ushort code, IRequest request)
        {
            var handler = GetHandler<IRequestHandler>(code);
            if (handler != null)
            {
                handler.Run(session, code, request);
            }
        }
        
        public void Response(Session session, ushort code, IResponse response)
        {
            var handler = GetHandler<IResponseHandler>(code);
            if (handler != null)
            {
                handler.Run(session, code, response);
            }
        }

        public void Message(Session session, ushort code, IMessage message)
        {
            var handler = GetHandler<IMessageHandler>(code);
            if (handler != null)
            {
                handler.Run(session, code, message);
            }
        }

        private static T GetHandler<T>(ushort code) where T : class
        {
            var type = MessageTypeHelper.GetHandler(code);
            if (type == null)
            {
                return null;
            }

            if (handlers.TryGetValue(type, out var handler))
            {
                return handler as T;
            }

            handler = Activator.CreateInstance(type) as T;
            if (handler == null)
            {
                return null;
            }

            handlers[type] = handler;
            return (T) handler;
        }
    }
}