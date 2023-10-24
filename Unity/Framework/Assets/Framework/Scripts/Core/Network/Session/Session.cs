using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Framework.Core
{
    public class Session
    {
        protected readonly Dictionary<int, Action<IResponse>> responseActions = new Dictionary<int, Action<IResponse>>();

        protected Network network;
        protected int channelId;
        protected int rpcId;

        public event Action onConnect;
        public event Action onDisconnect;
        public event Action<IResponse> onResponse;

        public int id
        {
            get
            {
                return channelId;
            }
        }
        
        public bool isConnect { get; private set; }

        public Session(Network network, int channelId)
        {
            this.network = network;
            this.channelId = channelId;
        }

        public virtual void Init()
        {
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
            rpcId += 1;
            request.rpcId = rpcId;
            
            var tcs = new TaskCompletionSource<IResponse>();
            responseActions[rpcId] = response =>
            {
                tcs.SetResult(response);
            };

            network.Send(channelId, request);
            return tcs.Task;
        }

        public virtual void Call(IMessage message)
        {
            network.Send(channelId, message);
        }
        
        public virtual void Reply(IResponse response)
        {
            network.Send(channelId, response);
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
                Log.Warning($"cannot find response callback {id}");
            }
            
            if (onResponse != null)
            {
                onResponse.Invoke(response);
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

        internal void OnError()
        {
            Disconnect();
        }

        private void Disconnect()
        {
            isConnect = false;
            network.Disconnect(channelId);
            if (onDisconnect != null)
            {
                onDisconnect.Invoke();
            }
        }

        public void Close()
        {
            Disconnect();
        }

        public virtual void Dispose()
        {
            channelId = 0;
            network = null;
            isConnect = false;
            onConnect = null;
            onDisconnect = null;
            onResponse = null;
        }
    }
}