using System;
using System.Collections.Generic;
using Unity.Collections;
using Framework.Pool;
using Framework.Serialization;

namespace Framework.Netcode
{
    public class NetworkMessageManager
    {
        private NetworkManager networkManager;
        private INetworkMessageSender messageSender;

        private readonly HashSet<uint> disconnectedClientIds = new HashSet<uint>();
        private readonly Dictionary<uint, List<SendQueueItem>> sendQueues = new Dictionary<uint, List<SendQueueItem>>();
        private readonly List<ReceiveQueueItem> receiveQueues = new List<ReceiveQueueItem>();

        private BufferWriter bufferWriterCache;
        private BufferReader bufferReaderCache;
        
        private readonly Dictionary<Type, int> messageTypes = new Dictionary<Type, int>()
        {
            { typeof(ConnectionRequestMessage), 0 },
            { typeof(ConnectionResponseMessage), 1 },
            { typeof(ClientConnectedMessage), 2 },
            { typeof(ClientDisconnectedMessage), 3 },
            { typeof(TimeSyncMessage), 4 },
            { typeof(DisconnectReasonMessage), 5 },
            { typeof(CreateObjetMessage), 6 },
            { typeof(DestroyObjectMessage), 7 },
        };

        private readonly List<MessageHandler> messageHandlers = new List<MessageHandler>()
        {
            MessageHandle<ConnectionRequestMessage>,
            MessageHandle<ConnectionResponseMessage>,
            MessageHandle<ClientConnectedMessage>,
            MessageHandle<ClientDisconnectedMessage>,
            MessageHandle<TimeSyncMessage>,
            MessageHandle<DisconnectReasonMessage>,
            MessageHandle<CreateObjetMessage>,
            MessageHandle<DestroyObjectMessage>,
        };

        private delegate void MessageHandler(BufferReader reader, in NetworkMessageContext context, NetworkMessageManager messageManager);

        public NetworkMessageManager(INetworkMessageSender messageSender)
        {
            this.messageSender = messageSender;
        }

        public void Initialize(NetworkManager networkManager)
        {
            this.networkManager = networkManager;
            bufferWriterCache = new BufferWriter(10240, Allocator.Persistent);
            bufferReaderCache = new BufferReader(NetworkMessageHeader.writeSize, allocator: Allocator.Persistent);
        }
        
        public void ProcessSendMessageQueue()
        {
            foreach (var kv in sendQueues)
            {
                var clientId = kv.Key;
                if (disconnectedClientIds.Contains(clientId))
                {
                    //Log.Error("Client {0} is not connected, but there are messages in the send queue. Dropping messages.", clientId);
                    continue;
                }
                
                var items = kv.Value;
                for (var i = 0; i < items.Count; i++)
                {
                    var item = items[i];

                    messageSender.Send(clientId, item.buffer);

                    item.Dispose();
                }
                
                items.Clear();
            }
            
            CleanupDisconnectedClients();
        }

        public void ProcessReceiveMessageQueue()
        {
            foreach (var item in receiveQueues)
            {
                var handle = messageHandlers[item.header.messageType];
                var context = new NetworkMessageContext(networkManager, item.senderId, item.header);
                
                handle.Invoke(item.reader, in context, this);
                item.Dispose();
            }
            
            receiveQueues.Clear();
        }

        public void SendMessage<T>(IReadOnlyList<uint> clientIds, in T message) where T : INetworkMessage
        {
            if (clientIds.Count == 0)
            {
                return;
            }

            var write = GetBufferWriteCache();
            message.Serialize(write);

            foreach (var clientId in clientIds)
            {
                SendInternal(clientId, write, typeof(T));
            }
        }
        
        public void SendMessage<T>(uint clientId, in T message) where T : INetworkMessage
        {
            var write = GetBufferWriteCache();
            message.Serialize(write);
            SendInternal(clientId, write, typeof(T));
        }

        private unsafe void SendInternal(uint clientId, in BufferWriter buffer, Type messageType)
        {
            var items = sendQueues[clientId];
            var messageHeader = new NetworkMessageHeader();
            messageHeader.messageType = messageTypes[messageType];

            var messageSize = buffer.length;
            messageHeader.messageSize = messageSize;
            
            var item = new SendQueueItem { buffer = new BufferWriter(NetworkMessageHeader.writeSize + messageSize, Allocator.TempJob) };
            item.buffer.Write(messageHeader);
            item.buffer.WriteBytes(buffer.GetUnsafePtr(), messageSize);
            
            items.Add(item);
        }

        public void ReceiveMessage(uint clientId, byte[] payload, int offset, int count)
        {
            var headerSize = NetworkMessageHeader.writeSize;

            var reader = GetBufferReaderCache();
            reader.CopyFrom(payload, headerSize, offset);
            reader.Read(out NetworkMessageHeader header);

            var messageSize = count - headerSize;
            if (messageSize != header.messageSize)
            {
                throw new Exception($"Invalid message size, buffer message size {messageSize}, header message size {header.messageSize}");
            }
            
            var item = new ReceiveQueueItem();
            item.senderId = clientId;
            item.header = header;
            item.reader = new BufferReader(payload, messageSize, offset + headerSize, Allocator.TempJob);
            
            receiveQueues.Add(item);
        }

        private static void MessageHandle<T>(BufferReader reader, in NetworkMessageContext context, NetworkMessageManager messageManager) where T : INetworkMessage, new()
        {
            using var message = new T();
            if (message.Deserialize(reader, in context))
            {
                message.Handle(in context);
            }
        }

        public void OnClientConnect(uint clientId)
        {
            if (!sendQueues.TryGetValue(clientId, out var items))
            {
                items = ListPool<SendQueueItem>.Get();
                sendQueues.Add(clientId, items);
            }
        }

        public void OnClientDisconnect(uint clientId)
        {
            disconnectedClientIds.Add(clientId);
        }

        private void CleanupDisconnectedClient(uint clientId)
        {
            if (sendQueues.TryGetValue(clientId, out var items))
            {
                foreach (var item in items)
                {
                    item.Dispose();
                }

                ListPool<SendQueueItem>.Release(items);
                sendQueues.Remove(clientId);
            }
        }

        private void CleanupDisconnectedClients()
        {
            foreach (var clientId in disconnectedClientIds)
            {
                CleanupDisconnectedClient(clientId);
            }

            disconnectedClientIds.Clear();
        }

        private BufferWriter GetBufferWriteCache()
        {
            bufferWriterCache.Truncate(0);
            return bufferWriterCache;
        }

        private BufferReader GetBufferReaderCache()
        {
            bufferReaderCache.Seek(0);
            return bufferReaderCache;
        }
        
        public void Shutdown()
        {
            foreach (var clientId in sendQueues.Keys)
            {
                OnClientDisconnect(clientId);
            }
            
            CleanupDisconnectedClients();

            foreach (var item in receiveQueues)
            {
                item.Dispose();
            }
            
            bufferWriterCache.Dispose();
            bufferReaderCache.Dispose();
            receiveQueues.Clear();
            networkManager = null;
            messageSender = null;
        }
    }

    internal struct ReceiveQueueItem
    {
        public BufferReader reader;
        public NetworkMessageHeader header;
        public uint senderId;

        public void Dispose()
        {
            reader.Dispose();
        }
    }

    internal struct SendQueueItem
    {
        public BufferWriter buffer;

        public void Dispose()
        {
            buffer.Dispose();
        }
    }
}