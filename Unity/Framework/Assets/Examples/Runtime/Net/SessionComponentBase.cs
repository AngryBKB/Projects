using System;
using System.Collections.Generic;
using System.Threading.Tasks;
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

        private readonly List<Action> connectHandlers = new List<Action>();
        private readonly List<Action> disconnectHandlers = new List<Action>();
        private readonly List<Action<IRequest>> requestHandlers = new List<Action<IRequest>>();
        private readonly List<Action<IResponse>> responseHandlers = new List<Action<IResponse>>();
        private readonly List<Action<IMessage>> messageHandlers = new List<Action<IMessage>>();

        public event Action onConnect
        {
            add
            {
                AddHandler(connectHandlers, value);
                if (session != null && value != null)
                {
                    session.onConnect += value;
                }
            }
            remove
            {
                RemoveHandler(connectHandlers, value);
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
                AddHandler(disconnectHandlers, value);
                if (session != null && value != null)
                {
                    session.onDisconnect += value;
                }
            }
            remove
            {
                RemoveHandler(disconnectHandlers, value);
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
                AddHandler(requestHandlers, value);
                if (session != null && value != null)
                {
                    session.onRequest += value;
                }
            }
            remove
            {
                RemoveHandler(requestHandlers, value);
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
                AddHandler(responseHandlers, value);
                if (session != null && value != null)
                {
                    session.onResponse += value;
                }
            }
            remove
            {
                RemoveHandler(responseHandlers, value);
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
                AddHandler(messageHandlers, value);
                if (session != null && value != null)
                {
                    session.onMessage += value;
                }
            }
            remove
            {
                RemoveHandler(messageHandlers, value);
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
            for (var i = 0; i < connectHandlers.Count; i++)
            {
                session.onConnect += connectHandlers[i];
            }

            for (var i = 0; i < disconnectHandlers.Count; i++)
            {
                session.onDisconnect += disconnectHandlers[i];
            }

            for (var i = 0; i < requestHandlers.Count; i++)
            {
                session.onRequest += requestHandlers[i];
            }

            for (var i = 0; i < responseHandlers.Count; i++)
            {
                session.onResponse += responseHandlers[i];
            }

            for (var i = 0; i < messageHandlers.Count; i++)
            {
                session.onMessage += messageHandlers[i];
            }
        }

        private void DetachExternal()
        {
            if (session == null)
            {
                return;
            }

            for (var i = 0; i < connectHandlers.Count; i++)
            {
                session.onConnect -= connectHandlers[i];
            }

            for (var i = 0; i < disconnectHandlers.Count; i++)
            {
                session.onDisconnect -= disconnectHandlers[i];
            }

            for (var i = 0; i < requestHandlers.Count; i++)
            {
                session.onRequest -= requestHandlers[i];
            }

            for (var i = 0; i < responseHandlers.Count; i++)
            {
                session.onResponse -= responseHandlers[i];
            }

            for (var i = 0; i < messageHandlers.Count; i++)
            {
                session.onMessage -= messageHandlers[i];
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
