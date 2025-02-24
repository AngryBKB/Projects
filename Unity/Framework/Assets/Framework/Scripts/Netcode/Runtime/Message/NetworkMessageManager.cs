using System;
using System.Collections.Generic;
using Framework.Logger;
using Framework.Serialization;

namespace Framework.Netcode
{
    public delegate void MessageHandler(NetworkConnection connection, BufferReader reader, in NetworkMessageContext context, NetworkMessageManager messageManager);

    public class NetworkMessageManager
    {
        private NetworkManager networkManager;

        private readonly Dictionary<Type, int> messageTypes = new Dictionary<Type, int>(10);
        private readonly List<MessageHandler> messageHandlers = new List<MessageHandler>(10);

        private Dictionary<int, List<MessageHandler>> customRegisterHandlers = new Dictionary<int, List<MessageHandler>>();

        public void Initialize(NetworkManager networkManager)
        {
            this.networkManager = networkManager;
            RegisterMessageHandlers();
        }
        
        private void RegisterMessageHandlers()
        {
            RegisterMessageHandler<SceneMessage>();
            RegisterMessageHandler<ReadyMessage>();
            RegisterMessageHandler<NotReadyMessage>();
            RegisterMessageHandler<ConnectionResponseMessage>();
            RegisterMessageHandler<ClientConnectedMessage>();
            RegisterMessageHandler<ClientDisconnectedMessage>();
            RegisterMessageHandler<TimeSyncMessage>();
            RegisterMessageHandler<DisconnectReasonMessage>();
            RegisterMessageHandler<CreateObjetMessage>();
            RegisterMessageHandler<DestroyObjectMessage>();
            RegisterMessageHandler<PingMessage>();
            RegisterMessageHandler<PongMessage>();
            RegisterMessageHandler<VariableUpdateMessage>();
            RegisterMessageHandler<ClientRpcMessage>();
            RegisterMessageHandler<ServerRpcMessage>();
        }
        
        public void RegisterMessageHandler<T>() where T : INetworkMessage, new()
        {
            var type = typeof(T);
            if (!messageTypes.ContainsKey(type))
            {
                messageTypes.Add(type, messageHandlers.Count);
                messageHandlers.Add(MessageHandle<T>);
            }
            else
            {
                Log.WarningFormat("already exist message type:{0}", type.FullName);
            }
        }

        public void ProcessMessage(NetworkConnection connection, ref BufferReader reader)
        {
            var headerSize = NetworkMessageHeader.writeSize;
            reader.Read(out NetworkMessageHeader header);

            var messageSize = reader.length - headerSize;
            if (messageSize != header.messageSize)
            {
                throw new Exception($"Invalid message size, buffer message size {messageSize}, header message size {header.messageSize}");
            }
            
            var handle = messageHandlers[header.messageType];
            var context = new NetworkMessageContext(networkManager, header);
                
            handle.Invoke(connection, reader, in context, this);
        }

        public void Serialize<T>(in T message, ref BufferWriter writer) where T : INetworkMessage
        {
            var position = writer.position;
            var headerSize = NetworkMessageHeader.writeSize;
            writer.Seek(position + headerSize);
            
            message.Serialize(writer);
            var end = writer.position;

            var header = new NetworkMessageHeader();
            header.messageType = messageTypes[typeof(T)];
            header.messageSize = end - (position + headerSize);

            writer.Seek(position);
            writer.Write(header);

            writer.Seek(end);
        }

        private static void MessageHandle<T>(NetworkConnection connection, BufferReader reader, in NetworkMessageContext context, NetworkMessageManager messageManager) where T : INetworkMessage, new()
        {
            var message = new T();

            try
            {
                if (message.Deserialize(connection, reader, in context))
                {
                    message.Handle(connection, in context);
                }
            }
            catch (Exception e)
            {
                Log.Exception(e);
            }
            finally
            {
                message.Dispose();
            }
        }
        
        public void Shutdown()
        {
            messageTypes.Clear();
            messageHandlers.Clear();
            networkManager = null;
        }
    }
}