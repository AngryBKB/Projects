using System;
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

        public event Action onConnect
        {
            add
            {
                if (session == null)
                {
                    return;
                }

                session.onConnect += value;
            }
            remove
            {
                if (session == null)
                {
                    return;
                }

                session.onConnect -= value;
            }
        }
        
        public event Action onDisconnect
        {
            add
            {
                if (session == null)
                {
                    return;
                }

                session.onDisconnect += value;
            }
            remove
            {
                if (session == null)
                {
                    return;
                }

                session.onDisconnect -= value;
            }
        }
        
        public event Action<IRequest> onRequest
        {
            add
            {
                if (session == null)
                {
                    return;
                }

                session.onRequest += value;
            }
            remove
            {
                if (session == null)
                {
                    return;
                }

                session.onRequest -= value;
            }
        }
        
        public event Action<IResponse> onResponse
        {
            add
            {
                if (session == null)
                {
                    return;
                }

                session.onResponse += value;
            }
            remove
            {
                if (session == null)
                {
                    return;
                }

                session.onResponse -= value;
            }
        }
        
        public event Action<IMessage> onMessage
        {
            add
            {
                if (session == null)
                {
                    return;
                }

                session.onMessage += value;
            }
            remove
            {
                if (session == null)
                {
                    return;
                }

                session.onMessage -= value;
            }
        }
        
        public void SetSession(ISession inSession)
        {
            if (session == inSession)
            {
                return;
            }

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
            var players = session.GetEntity().GetComponentInParent<PlayersComponent>();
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
            if (session == null)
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
            if (session == null)
            {
                return null;
            }
            
            var response = session.Call(request);
#if !Server
            GameApplication.events.Dispatch(NetEventType.OnNetCall, request);
#endif

            return response;
        }

        public void Send(IMessage message)
        {
            if (session == null)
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
    }
}