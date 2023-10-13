using System;
using System.Collections.Generic;
using Framework.Core;

namespace Examples
{
    public class MessageDispatcher : IMessageDispatcher
    {
        private static readonly Dictionary<ushort, object> handlers = new Dictionary<ushort, object>();

        public void Request(Session session, ushort code, IRequest request)
        {
            var ins = GetHandler<IRequestHandler>(code);
            if (ins != null)
            {
                ins.Run(session, request);
            }
        }
        
        public void Response(Session session, ushort code, IResponse response)
        {
            var ins = GetHandler<IResponseHandler>(code);
            if (ins != null)
            {
                ins.Run(session, response);
            }
        }

        public void Message(Session session, ushort code, IMessage message)
        {
            var ins = GetHandler<IMessageHandler>(code);
            if (ins != null)
            {
                ins.Run(session, message);
            }
        }

        private static T GetHandler<T>(ushort code) where T : class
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