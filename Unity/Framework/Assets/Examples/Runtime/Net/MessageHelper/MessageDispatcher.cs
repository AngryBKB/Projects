using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using Framework.Core;

namespace Examples
{
    public class MessageDispatcher : IMessageDispatcher
    {
        private readonly Dictionary<ushort, object> handlers = new Dictionary<ushort, object>();

        public void Request(Session session, ushort code, IRequest request)
        {
            var handler = GetHandler<IRequestHandler>(code);
            if (handler != null)
            {
                handler.Run(session, request);
            }
        }
        
        public void Response(Session session, ushort code, IResponse response)
        {
            var handler = GetHandler<IResponseHandler>(code);
            if (handler != null)
            {
                handler.Run(session, response);
            }
        }

        public void Message(Session session, ushort code, IMessage message)
        {
            var handler = GetHandler<IMessageHandler>(code);
            if (handler != null)
            {
                handler.Run(session, message);
            }
        }

        private T GetHandler<T>(ushort code) where T : class
        {
            if (handlers.TryGetValue(code, out var handler))
            {
                return handler as T;
            }
            
            var type = MessageTypeHelper.GetHandler(code);
            if (type == null)
            {
                return null;
            }

            handler = Activator.CreateInstance(type) as T;
            if (handler == null)
            {
                return null;
            }

            handlers.Add(code, handler);
            return (T)handler;
        }
    }
}