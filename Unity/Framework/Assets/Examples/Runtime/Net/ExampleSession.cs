using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Framework.Compress;
using Framework.Core.Game;
using Framework.EntityComponent;
using Framework.Logger;
using Framework.Network;
using Framework.Pool;

namespace Examples
{
    public class ExampleSession : Session, ISession, IEntityOwner
    {
        private Entity entity;
        private readonly Dictionary<int, Action<IResponse>> responseActions = new Dictionary<int, Action<IResponse>>();

        private readonly MemoryStreamPool pool = new MemoryStreamPool();
        private readonly IMessageSerializer serializer = new MessageSerializer();
        private readonly IMessageDispatcher dispatcher = new MessageDispatcher();
        
        public event Action<IRequest> onRequest;
        public event Action<IResponse> onResponse;
        public event Action<IMessage> onMessage;

        public ExampleSession(NetworkBase network, int channelId, Entity entity) : base(network, channelId)
        {
            this.entity = entity;
            var bridgeComponent = entity.AddComponent<SessionBridgeComponent>();
            bridgeComponent.session = this;
        }

        public Entity GetEntity()
        {
            return entity;
        }

        public T AddComponent<T>() where T : ComponentBase, new()
        {
            return entity.AddComponent<T>();
        }

        public T GetComponent<T>()
        {
            return entity.GetComponent<T>();
        }

        public T GetComponentInParent<T>()
        {
            return entity.GetComponentInParent<T>();
        }
        
        public virtual void Call(IRequest request, Action<IResponse> action)
        {
            rpcId += 1;
            request.rpcId = rpcId;
            if (action != null)
            {
                responseActions[rpcId] = action;
            }
            
            Send(request);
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
            Send((object)message);
        }
        
        public virtual void Reply(IResponse response)
        {
            Send(response);
        }
        
        private void Send(object value)
        {
            var stream = pool.Get();
            serializer.Serialize(value, stream);
            stream.Seek(0, SeekOrigin.Begin);
            
            var compressStream = pool.Get();
            GZipCompressor.Compress(stream, compressStream);
            compressStream.Seek(0, SeekOrigin.Begin);
            
            base.Send(compressStream);

            pool.Release(compressStream);
            pool.Release(stream);
        }

        public override void OnReceive(byte[] payload, int offset, int count)
        {
            var stream = pool.Get();
            GZipCompressor.Decompress(payload, offset, count, stream);
            stream.Seek(0, SeekOrigin.Begin);
            
            var code = serializer.Deserialize(stream, out var message);
            pool.Release(stream);

#if Server
            if (!AllowCurrentConnection(code))
            {
                return;
            }

            MarkPlayerActivity();
#endif
            DispatchMessage(code, message);
        }
        
#if Server
        private bool AllowCurrentConnection(ushort code)
        {
            if (code == MessageCode.C2S_Login || code == MessageCode.C2S_Reconnect)
            {
                return true;
            }

            var players = GetComponentInParent<PlayersComponent>();
            if (players == null)
            {
                return true;
            }

            return players.AllowMessage(this);
        }

        private void MarkPlayerActivity()
        {
            var playerComponent = GetComponent<PlayerComponent>();
            var player = playerComponent != null ? playerComponent.player : null;
            if (player == null)
            {
                return;
            }

            var ping = player.GetComponent<PingComponent>();
            if (ping != null)
            {
                ping.NotifyActivity();
            }

            var players = GetComponentInParent<PlayersComponent>();
            if (players != null)
            {
                players.Touch(player);
            }
        }
#endif

        private void DispatchMessage(ushort code, object value)
        {
            if (value is IRequest request)
            {
                if (dispatcher != null)
                {
                    dispatcher.Request(this, code, request);
                }
        
                OnRequest(request);
            }
            else if (value is IResponse response)
            {
                if (dispatcher != null)
                {
                    dispatcher.Response(this, code, response);
                }
                
                OnResponse(response);
            }
            else if (value is IMessage message)
            {
                if (dispatcher != null)
                {
                    dispatcher.Message(this, code, message);
                }
                
                OnMessage(message);
            }
            else
            {
                var type = value == null ? "null" : value.GetType().FullName;
                Log.ErrorFormat("message error {0} {1}", value, type);
            }
        }

        private void OnRequest(IRequest request)
        {
            if (onRequest != null)
            {
                onRequest.Invoke(request);
            }
        }
        
        private void OnResponse(IResponse response)
        {
            var id = response.rpcId;
            if (responseActions.TryGetValue(id, out var action))
            {
                responseActions.Remove(id);
                action(response);
            }
            else
            {
                Log.WarningFormat("cannot find response callback {0}", id);
            }
            
            if (onResponse != null)
            {
                onResponse.Invoke(response);
            }
        }
        
        private void OnMessage(IMessage message)
        {
            if (onMessage != null)
            {
                onMessage.Invoke(message);
            }
        }

        public override void Dispose()
        {
            if (entity != null)
            {
                ObjectBase.Destroy(entity);
                entity = null;
            }
            
            pool.Dispose();
            base.Dispose();
        }
    }

    public class SessionBridgeComponent : ComponentBase
    {
        public Session session;
    }

    public static class SessionEx
    {
        public static void Call(this Session session, IRequest request, Action<IResponse> action)
        {
            if (session is ISession sessionCall)
            {
                sessionCall.Call(request, action);
            }
        }
        
        public static Task<IResponse> Call(this Session session, IRequest request)
        {
            if (session is ISession sessionCall)
            {
                return sessionCall.Call(request);
            }

            return null;
        }

        public static void Send(this Session session, IMessage message)
        {
            if (session is ISession sessionSend)
            {
                sessionSend.Send(message);
            } 
        }

        public static void Reply(this Session session, IResponse response)
        {
            if (session is ISession sessionEx)
            {
                sessionEx.Reply(response);
            }
        }
    }
}