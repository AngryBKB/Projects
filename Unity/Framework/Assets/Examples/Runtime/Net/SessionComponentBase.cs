using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Framework.ActionLists;
using Framework.Core.Game;
using Framework.EntityComponent;

namespace Examples
{
    public class SessionComponentBase : ComponentBase
    {
        public ISession session { get; private set; }

        public bool isEmpty
        {
            get
            {
                return session == null;
            }
        }

        private readonly ActionList connectHandlers = new ActionList();
        private readonly ActionList disconnectHandlers = new ActionList();
        private readonly ActionTList<IRequest> requestHandlers = new ActionTList<IRequest>();
        private readonly ActionTList<IResponse> responseHandlers = new ActionTList<IResponse>();
        private readonly ActionTList<IMessage> messageHandlers = new ActionTList<IMessage>();

        public event Action onConnect
        {
            add
            {
                connectHandlers.Add(value);
                if (session != null && value != null)
                {
                    session.onConnect += value;
                }
            }
            remove
            {
                connectHandlers.Remove(value);
                if (session != null && value != null)
                {
                    session.onConnect -= value;
                }
            }
        }
        
        public event Action onDisconnect
        {
            add
            {
                disconnectHandlers.Add(value);
                if (session != null && value != null)
                {
                    session.onDisconnect += value;
                }
            }
            remove
            {
                disconnectHandlers.Remove(value);
                if (session != null && value != null)
                {
                    session.onDisconnect -= value;
                }
            }
        }
        
        public event Action<IRequest> onRequest
        {
            add
            {
                requestHandlers.Add(value);
                if (session != null && value != null)
                {
                    session.onRequest += value;
                }
            }
            remove
            {
                requestHandlers.Remove(value);
                if (session != null && value != null)
                {
                    session.onRequest -= value;
                }
            }
        }
        
        public event Action<IResponse> onResponse
        {
            add
            {
                responseHandlers.Add(value);
                if (session != null && value != null)
                {
                    session.onResponse += value;
                }
            }
            remove
            {
                responseHandlers.Remove(value);
                if (session != null && value != null)
                {
                    session.onResponse -= value;
                }
            }
        }
        
        public event Action<IMessage> onMessage
        {
            add
            {
                messageHandlers.Add(value);
                if (session != null && value != null)
                {
                    session.onMessage += value;
                }
            }
            remove
            {
                messageHandlers.Remove(value);
                if (session != null && value != null)
                {
                    session.onMessage -= value;
                }
            }
        }
        
        public void SetSession(ISession inSession)
        {
            if (session == inSession)
            {
                return;
            }

            DetachExternal();
            Unbind();
            session = inSession;
            if (session == null)
            {
                return;
            }

            session.onConnect += OnConnect;
            session.onDisconnect += OnDisconnect;
            session.onRequest += OnRequest;
            session.onResponse += OnResponse;
            session.onMessage += OnMessage;
            session.onDispose += OnDispose;
            AttachExternal();
        }
        
        public void Call(IRequest request, Action<IResponse> action)
        {
            if (session == null || !AllowOutgoing(request))
            {
                return;
            }

            session.Call(request, action);
            OnCall(request);
        }

        public Task<IResponse> Call(IRequest request)
        {
            if (session == null || !AllowOutgoing(request))
            {
                return Task.FromResult<IResponse>(null);
            }
            
            var response = session.Call(request);
            OnCall(request);
            return response;
        }

        public void Send(IMessage message)
        {
            if (session == null || !AllowOutgoing(message))
            {
                return;
            }

            session.Send(message);
            OnSend(message);
        }

        public void Close()
        {
            if (session != null)
            {
                session.Close();
            }
        }

        protected virtual void OnConnect()
        {
        }

        protected virtual void OnDisconnect()
        {
        }

        protected virtual void OnResponse(IResponse response)
        {
        }

        protected virtual void OnCall(IRequest request)
        {
        }

        protected virtual void OnSend(IMessage message)
        {
        }

        protected virtual bool AllowOutgoing(object message)
        {
            return true;
        }

        private void OnRequest(IRequest request)
        {
        }

        private void OnMessage(IMessage message)
        {
        }

        private void OnDispose()
        {
            Unbind();
            session = null;
        }

        private void Unbind()
        {
            if (session == null)
            {
                return;
            }

            session.onConnect -= OnConnect;
            session.onDisconnect -= OnDisconnect;
            session.onRequest -= OnRequest;
            session.onResponse -= OnResponse;
            session.onMessage -= OnMessage;
            session.onDispose -= OnDispose;
        }

        private void AttachExternal()
        {
            foreach(var handler in connectHandlers)
            {
                session.onConnect += handler;
            }

            foreach(var handler in disconnectHandlers)
            {
                session.onDisconnect += handler;
            }

            foreach(var handler in requestHandlers)
            {
                session.onRequest += handler;
            }

            foreach(var handler in responseHandlers)
            {
                session.onResponse += handler;
            }

            foreach(var handler in messageHandlers)
            {
                session.onMessage += handler;
            }
        }

        private void DetachExternal()
        {
            if (session == null)
            {
                return;
            }

            foreach(var handler in connectHandlers)
            {
                session.onConnect -= handler;
            }

            foreach(var handler in disconnectHandlers)
            {
                session.onDisconnect -= handler;
            }

            foreach(var handler in requestHandlers)
            {
                session.onRequest -= handler;
            }

            foreach(var handler in responseHandlers)
            {
                session.onResponse -= handler;
            }

            foreach(var handler in messageHandlers)
            {
                session.onMessage -= handler;
            }
        }

        private static void AddHandler<T>(List<T> handlers, T handler)
        {
            if (handler != null)
            {
                handlers.Add(handler);
            }
        }

        private static void RemoveHandler<T>(List<T> handlers, T handler)
        {
            if (handler != null)
            {
                handlers.Remove(handler);
            }
        }
    }
}
