using System;
using Framework.Logger;
using Framework.Serialization;

namespace Framework.Netcode
{
    public class NetworkMessageManager
    {
        private NetworkManager networkManager;

        internal void Initialize(NetworkManager networkManager)
        {
            this.networkManager = networkManager;
        }

        public void ProcessMessage(NetworkConnection connection, ref BufferReader reader)
        {
            reader.Read(out NetworkMessageHeader header);

            var messageSize = reader.length - NetworkMessageHeader.writeSize;
            if (messageSize < header.messageSize)
            {
                throw new Exception($"Invalid message size, buffer message size {messageSize}, header message size {header.messageSize}");
            }

            if (header.messageType < 0 || header.messageType >= NetworkMessageHandlers.messageHandlers.Count)
            {
                throw new Exception($"Invalid message type {header.messageType}");
            }
            
            var handle = NetworkMessageHandlers.messageHandlers[header.messageType];
            var context = new NetworkMessageContext(networkManager, header);
                
            handle.Invoke(connection, reader, in context, this);
        }

        public void Serialize<T>(in T message, ref BufferWriter writer) where T : INetworkMessage
        {
            var position = writer.position;
            var headerSize = NetworkMessageHeader.writeSize;
            var start = position + headerSize;
            writer.Seek(start);
            
            message.Serialize(writer);
            var end = writer.position;

            var header = new NetworkMessageHeader();
            header.messageType = NetworkMessageHandlers.messageTypes[typeof(T)];
            header.messageSize = end - start;

            writer.Seek(position);
            writer.Write(header);

            writer.Seek(end);
        }

        internal static void MessageHandle<T>(NetworkConnection connection, BufferReader reader, in NetworkMessageContext context, NetworkMessageManager messageManager) where T : INetworkMessage, new()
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
        
        internal void Shutdown()
        {
            networkManager = null;
        }
    }
}