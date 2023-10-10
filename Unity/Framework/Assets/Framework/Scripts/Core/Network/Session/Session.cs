using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Framework.Core
{
    public class Session
    {
        protected readonly Dictionary<int, Callback<IResponse>> responseBacks = new Dictionary<int, Callback<IResponse>>();

        protected readonly Service service;
        protected readonly Channel channel;
        protected readonly int channelId;
        protected int rpcId;
        
        protected IMessageSerializer serializer;
        protected IMessageDispatcher dispatcher;
        
        public event Callback onConnect;
        public event Callback onDisconnect;
        public event Callback<int> onResponse; 

        public bool isConnect
        {
            get
            {
                return channel.isConnect;
            }
        }

        public Session(Service service, int channelId)
        {
            this.service = service;
            this.channelId = channelId;
            channel = service.GetChannel(channelId);
        }

        public virtual void Init()
        {
            
        }
        
        public virtual void Call(IRequest request, Callback<IResponse> callback)
        {
            rpcId += 1;
            request.rpcId = rpcId;

            Send(request);

            if (callback != null)
            {
                responseBacks[rpcId] = callback;
            }
        }

        public virtual Task<IResponse> Call(IRequest request)
        {
            rpcId += 1;
            request.rpcId = rpcId;
            
            var tcs = new TaskCompletionSource<IResponse>();
            responseBacks[rpcId] = response =>
            {
                tcs.SetResult(response);
            };

            Send(request);
            return tcs.Task;
        }

        private void Send(IRequest request)
        {
            var stream = service.pool.Get();

            serializer.Serialize(request, stream);
            stream.Seek(0, SeekOrigin.Begin);
            Send(stream);

            service.pool.Release(stream);
        }

        public virtual void Call(IMessage message)
        {
            var stream = service.pool.Get();

            serializer.Serialize(message, stream);
            stream.Seek(0, SeekOrigin.Begin);
            Send(stream);

            service.pool.Release(stream);
        }
        
        public virtual void Reply(IResponse response)
        {
            var stream = service.pool.Get();

            serializer.Serialize(response, stream);
            stream.Seek(0, SeekOrigin.Begin);
            Send(stream);

            service.pool.Release(stream);
        }

        public virtual void OnRead(MemoryStream stream)
        {
            var message = serializer.Deserialize(stream);
            OnRead(message);
        }

        protected virtual void OnRead(object obj)
        {
            if (obj is IRequest request)
            {
                dispatcher.Request(this, request);
            }
            else if (obj is IResponse response)
            {
                var id = response.rpcId;
                if (responseBacks.TryGetValue(id, out var callback))
                {
                    responseBacks.Remove(id);
                    callback(response);
                }
                else
                {
                    Log.Warning($"cannot find response callback {id}");
                }

                dispatcher.Response(this, response);

                if (onResponse != null)
                {
                    onResponse.Invoke(response.error);
                }
            }
            else if (obj is IMessage message)
            {
                dispatcher.Message(this, message);
            }
            else
            {
                Log.Error("read error");
            }
        }

        public void Send(byte[] bytes)
        {
            service.Send(channelId, bytes);
        }

        public void Send(Stream stream)
        {
            service.Send(channelId, stream);
        }

        internal virtual void OnConnect()
        {
            if (onConnect != null)
            {
                onConnect.Invoke();
            }
        }

        internal virtual void OnDisconnect()
        {
            if (onDisconnect != null)
            {
                onDisconnect.Invoke();
            }
        }

        public void SetMessageSerializer(IMessageSerializer s)
        {
            serializer = s;
        }

        public void SetMessageDispatcher(IMessageDispatcher d)
        {
            dispatcher = d;
        }

        public virtual void Dispose()
        {
        }
    }
}