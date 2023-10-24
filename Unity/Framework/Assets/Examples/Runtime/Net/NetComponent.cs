using System;
using System.Threading.Tasks;
using Framework.Core;
using Framework.Entity;

namespace Examples
{
    public class NetComponent : ComponentBase
    {
        private Session session;
        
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

                session.onConnect += value;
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

                session.onDisconnect += value;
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

                session.onResponse += value;
            }
        }
        
        public void Set(Session s)
        {
            session = s;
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
#if Server
            Players.RemovePlayer(session);
#else
            Game.events.Dispatch(EventType.OnNetDisconnect);
#endif
            session = null;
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

#if Server
#else
            session.Call(request, Action);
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
    }
}