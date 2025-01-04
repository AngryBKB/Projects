using System;
using System.Threading.Tasks;
using Framework.Core.Game;
using Framework.ECS;
using Framework.Network;
using Framework.Core;

namespace Examples
{
    public class SessionComponent : ComponentBase
    {
        public ISession session { get; private set; }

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
        
        public void SetSession(ISession inSession)
        {
            session = inSession;
            session.onConnect += OnConnect;
            session.onDisconnect += OnDisconnect;
            session.onResponse += OnResponse;
            session.onDispose += Dispose;
        }
        
        private void OnConnect()
        {
#if Server
            
#else
            GameApplication.events.Dispatch(EventType.OnNetConnect);
#endif
        }

        private void OnDisconnect()
        {
#if Server
#else
            GameApplication.events.Dispatch(EventType.OnNetDisconnect);
#endif
        }

        private static void OnResponse(IResponse response)
        {
#if !Server
            GameApplication.events.Dispatch(EventType.OnNetResponse, response);
#endif
        }
        
        public void Call(IRequest request, Action<IResponse> action)
        {
            if (session == null)
            {
                return;
            }

            session.Call(request, action);
            
#if Server
#else
            GameApplication.events.Dispatch(EventType.OnNetCall);
#endif
        }

        public void Send(IMessage message)
        {
            if (session == null)
            {
                return;
            }

            session.Send(message);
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
            GameApplication.events.Dispatch(EventType.OnNetCall);
#endif

            return response;
        }

        public void Close()
        {
            if (session != null)
            {
                //OnDisconnect();
                session.Close();
                session = null;
            }
        }

        private void Dispose()
        {
#if Server
            var s = session as Session;
            var players = s.parent.GetComponent<PlayersComponent>();
            players.RemovePlayer(s);
#endif
            
            session.onConnect -= OnConnect;
            session.onDisconnect -= OnDisconnect;
            session.onResponse -= OnResponse;
            session.onDispose -= Dispose;
            
            session = null;
        }
    }
}