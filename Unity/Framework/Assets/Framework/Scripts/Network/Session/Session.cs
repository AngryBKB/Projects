using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Framework.ECS;
using Framework.Logger;
using Framework.Core.Game;

namespace Framework.Network
{
    public class Session : Entity
#if !Server
        , ISession
#endif
    {
        protected readonly Dictionary<int, Action<IResponse>> responseActions = new Dictionary<int, Action<IResponse>>();

        protected NetworkImpl network;
        public int channelId { get; private set; }
        protected int rpcId;

        public event Action onConnect;
        public event Action onDisconnect;
        public event Action<IRequest> onRequest;
        public event Action<IResponse> onResponse;
        public event Action<IMessage> onMessage; 
        public event Action onDispose;

        private bool isClosed;
        
        public bool isConnect { get; private set; }

        public Session(NetworkImpl network, int channelId, Entity p) : base(nameof(Session), p)
        {
            this.network = network;
            this.channelId = channelId;
            isConnect = false;
        }
        
        public virtual void Call(IRequest request, Action<IResponse> action)
        {
            rpcId += 1;
            request.rpcId = rpcId;
            network.Send(channelId, request);
            if (action != null)
            {
                responseActions[rpcId] = action;
            }
        }

        public virtual Task<IResponse> Call(IRequest request)
        {
            var tcs = new TaskCompletionSource<IResponse>();
            Action<IResponse> action = response =>
            {
                tcs.SetResult(response);
            };

            Call(request, action);
            return tcs.Task;
        }

        public virtual void Send(IMessage message)
        {
            network.Send(channelId, message);
        }
        
        public virtual void Reply(IResponse response)
        {
            network.Send(channelId, response);
        }

        internal void OnRequest(IRequest request)
        {
            if (onRequest != null)
            {
                onRequest.Invoke(request);
            }
        }

        internal void OnResponse(IResponse response)
        {
            var id = response.rpcId;
            if (responseActions.TryGetValue(id, out var action))
            {
                responseActions.Remove(id);
                action(response);
            }
            else
            {
                Log.Warning("cannot find response callback {0}", id);
            }
            
            if (onResponse != null)
            {
                onResponse.Invoke(response);
            }
        }

        internal void OnMessage(IMessage message)
        {
            if (onMessage != null)
            {
                onMessage.Invoke(message);
            }
        }

        internal virtual void OnAccept()
        {
            isConnect = true;
        }

        internal virtual void OnConnect()
        {
            isConnect = true;
            if (onConnect != null)
            {
                onConnect.Invoke();
            }
        }

        internal void OnDisconnect()
        {
            isConnect = false;
            if (onDisconnect != null)
            {
                onDisconnect.Invoke();
            }
        }

        public void ForceUpdate()
        {
            network.Update();
        }

        public void Close()
        {
            OnDisconnect();
            network.CloseChannel(channelId);
        }

        public virtual void Dispose()
        {
            if (isClosed)
            {
                return;
            }

            isClosed = true;
            if (onDispose != null)
            {
                onDispose.Invoke();
            }
            
            channelId = 0;
            network = null;
            isConnect = false;
            onConnect = null;
            onDisconnect = null;
            onResponse = null;
            onDispose = null;
        }

        internal void DestroyInternal()
        {
            Destroy(this);
        }
    }
}