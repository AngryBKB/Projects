using System;
using System.Threading.Tasks;
using Framework.Core;
using Framework.ECS;

namespace Examples
{
    public class SessionComponent : ComponentBase
    {
        public Session session { get; private set; }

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
        
        public void SetSession(Session inSession)
        {
            session = inSession;
            session.onConnect += OnConnect;
            session.onDisconnect += OnDisconnect;
            session.onResponse += OnResponse;
        }
        
        private void OnConnect()
        {
#if Server
            
#else
            Game.events.Dispatch(EventType.OnNetConnect);
#endif
        }

        private void OnDisconnect()
        {
            OnDisconnectInternal();
            session = null;
        }

        private void OnDisconnectInternal()
        {
#if Server
            var players = session.parent.GetComponent<PlayersComponent>();
            players.RemovePlayer(session);
#else
            Game.events.Dispatch(EventType.OnNetDisconnect);
#endif
        }

        private static void OnResponse(IResponse response)
        {
#if !Server
            Game.events.Dispatch(EventType.OnNetResponse, response);
#endif
        }
        
        public void Call(IRequest request, Action<IResponse> Action)
        {
            if (session == null)
            {
                return;
            }

            session.Call(request, Action);
            
#if Server
#else
            Game.events.Dispatch(EventType.OnNetCall);
#endif
        }

        public void Call(IMessage message)
        {
            if (session == null)
            {
                return;
            }

            session.Call(message);
        }

        public Task<IResponse> Call(IRequest request)
        {
            if (session == null)
            {
                return null;
            }
            
            var response = session.Call(request);
#if Server
#else
            Game.events.Dispatch(EventType.OnNetCall);
#endif

            return response;
        }

        public void Close()
        {
            if (session != null)
            {
                OnDisconnectInternal();

                session.Close();
                session = null;
            }
        }
    }
}