using System.Net;
using System.Threading.Tasks;
using UnityEngine;

namespace Framework.Core
{
    public class NetManager : Manager
    {
        [SerializeField]
        private string ip = "127.0.0.1";
        
        [SerializeField]
        private int port = 7788;

        [SerializeField]
        private NetworkProtocol protocol = NetworkProtocol.Tcp;

        private Network network;
        public Session session;

        public event Callback onConnect;
        public event Callback onDisconnect;

        public void Connect()
        {
            NetDispose();
            
            network = new Network(protocol);
            session = network.Connect(new IPEndPoint(IPAddress.Parse(ip), port));
            session.onConnect += OnConnect;
            session.onDisconnect += OnDisconnect;
            session.onResponse += OnResponse;
        }

        private void OnConnect()
        {
            Game.events.Dispatch(EventType.OnNetConnect);
            if (onConnect != null)
            {
                onConnect.Invoke();
            }
        }

        private void OnDisconnect()
        {
            Game.events.Dispatch(EventType.OnNetDisconnect);
            if (onDisconnect != null)
            {
                onDisconnect.Invoke();
            }
        }

        private void OnResponse(int error)
        {
            Game.events.Dispatch(EventType.OnNetResponse, error);
        }
        
        public virtual void Call(IRequest request, Callback<IResponse> callback)
        {
            if (session == null || callback == null)
            {
                return;
            }

            session.Call(request, callback);
            Game.events.Dispatch(EventType.OnNetCall);
        }

        public virtual Task<IResponse> Call(IRequest request)
        {
            if (session == null)
            {
                return null;
            }
            
            Game.events.Dispatch(EventType.OnNetCall);
            return session.Call(request);
        }

        protected override void Update()
        {
            if (network != null)
            {
                network.Update();
            }
        }

        private void NetDispose()
        {
            if (session != null)
            {
                session.Dispose();
                session = null;
            }
            
            if (network != null)
            {
                network.Dispose();
                network = null;
            }
        }

        public override void Dispose()
        {
            NetDispose();
            base.Dispose();
        }
    }
}