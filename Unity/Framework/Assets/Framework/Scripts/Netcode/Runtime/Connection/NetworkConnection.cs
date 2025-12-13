using System.Collections.Generic;
using Framework.Serialization;
using Unity.Collections;
using Cache = Framework.Pool.Cache;

namespace Framework.Netcode
{
    public abstract class NetworkConnection
    {
        public readonly NetworkManager networkManager;
        public readonly int channelId;
        public bool isAuthenticated { get; internal set; }
        public bool isReady { get; internal set; }
        public NetworkObject playerObject { get; internal set; }

        protected readonly Queue<BufferWriter> sendQueues = new Queue<BufferWriter>();
        protected readonly Queue<BufferReader> receiveQueues = new Queue<BufferReader>();
        
        private float lastPingTime;
        internal MovingAverage rttMovingAverage = new MovingAverage(50, NetworkTimeSystem.DefaultPingValue);

        public virtual float rtt
        {
            get
            {
                return rttMovingAverage.value;
            }
        }
        
        public virtual bool isLocalConnection
        {
            get
            {
                return false;
            }
        }
        
        internal NetworkConnection(NetworkManager networkManager, int channelId)
        {
            this.networkManager = networkManager;
            this.channelId = channelId;
        }

        public void Send<T>(in T message) where T : INetworkMessage
        {
            using var pooled = BufferPool.GetWriter();
            var writer = pooled.writer;
            
            networkManager.messageManager.Serialize(message, ref writer);
            Send(in writer);
        }
        
        public unsafe void Send(in BufferWriter buffer)
        {
            var size = buffer.length;
            var writer = BufferPool.GetWriterInternal();
            writer.WriteBytes(buffer.GetUnsafePtr(), size);
            sendQueues.Enqueue(writer);
        }

        public virtual void EarlyUpdate()
        {
            ProcessReceivedMessageQueue();
        }

        public virtual void LateUpdate()
        {
            SendPing();
            ProcessSendMessageQueue();
        }

        protected virtual void ProcessReceivedMessageQueue()
        {
            while (receiveQueues.Count > 0)
            {
                var item = receiveQueues.Dequeue();
                networkManager.messageManager.ProcessMessage(this, ref item);
                
                BufferPool.Release(item);
            }
        }
        
        internal virtual void ProcessSendMessageQueue()
        {
            while (sendQueues.Count > 0)
            {
                var item = sendQueues.Dequeue();
                
                Cache.ToArray(item, out var bytes);
                networkManager.connectionManager.Send(channelId, bytes, 0, item.length);
                
                BufferPool.Release(item);
            }
        }

        private void SendPing()
        {
            if (isLocalConnection || !isAuthenticated)
            {
                return;
            }
            
            var time = networkManager.serverTime.time;
            if (time - lastPingTime > NetworkTimeSystem.PingInterval)
            {
                var message = new PingMessage();
                message.localTime = time;
                
                Send(message);
                
                lastPingTime = time;
                message.Dispose();
            }
        }
        
        public void ReceivedMessage(byte[] payload, int offset, int count)
        {
            var reader = BufferPool.GetReaderInternal(count);
            reader.CopyFrom(payload, count, offset);
            receiveQueues.Enqueue(reader);
        }
        
        public virtual void Disconnect()
        {
            networkManager.connectionManager.DisconnectChannel(channelId);
        }

        public virtual void Cleanup()
        {
            while (sendQueues.Count > 0)
            {
                var item = sendQueues.Dequeue();
                BufferPool.Release(item);
            }

            while (receiveQueues.Count > 0)
            {
                var item = receiveQueues.Dequeue();
                BufferPool.Release(item);
            }
            
            playerObject = null;
        }

#if UNITY_EDITOR
        internal virtual void ToString(System.Text.StringBuilder stringBuilder)
        {
            stringBuilder.AppendFormat("channelId:{0}, isAuthenticated:{1}, playerObject:{2}, rtt:{3}", channelId, isAuthenticated, playerObject == null ? "0" : playerObject.networkObjectId, rtt);
        }
#endif
    }
}