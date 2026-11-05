using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Framework.Core.Game;
using Framework.EntityComponent;
using Framework.Core;

namespace Examples
{
    public class SessionComponent : ComponentBase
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
        
        private void OnConnect()
        {
#if !Server
            GameApplication.events.Dispatch(NetEventType.OnNetConnect);
#endif
        }

        private void OnDisconnect()
        {
#if !Server
            GameApplication.events.Dispatch(NetEventType.OnNetDisconnect);
#else
            var s = session as Framework.Network.Session;
            var players = session.GetComponentInParent<PlayersComponent>();
            players.OnConnectionLost(s);
#endif
        }

        private static void OnRequest(IRequest request)
        {
            
        }

        private static void OnResponse(IResponse response)
        {
#if !Server
            GameApplication.events.Dispatch(NetEventType.OnNetResponse, response);
#endif
        }

        private static void OnMessage(IMessage message)
        {
            
        }
        
        public void Call(IRequest request, Action<IResponse> action)
        {
            if (session == null || !AllowOutgoing(request))
            {
                return;
            }

            session.Call(request, action);
            
#if !Server
            GameApplication.events.Dispatch(NetEventType.OnNetCall, request);
#endif
        }

        public Task<IResponse> Call(IRequest request)
        {
            if (session == null || !AllowOutgoing(request))
            {
                return Task.FromResult<IResponse>(null);
            }
            
            var response = session.Call(request);
#if !Server
            GameApplication.events.Dispatch(NetEventType.OnNetCall, request);
#endif

            return response;
        }

        public void Send(IMessage message)
        {
            if (session == null || !AllowOutgoing(message))
            {
                return;
            }

            session.Send(message);
            
#if !Server
            GameApplication.events.Dispatch(NetEventType.OnNetSend);
#endif
        }

        public void Close()
        {
            if (session != null)
            {
                session.Close();
            }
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

        private bool AllowOutgoing(object message)
        {
#if !Server
            return ClientConnection.AllowOutgoing(entity, message);
#else
            return true;
#endif
        }
    }
}