using System.Collections.Generic;
using Framework.Logger;
using Framework.Serialization;
using Unity.Collections;
using Cache = Framework.Pool.Cache;

namespace Framework.Netcode
{
    public abstract class NetworkConnection
    {
        public readonly NetworkManager networkManager;
        public readonly int channelId;
        public NetworkObject playerObject { get; internal set; }

        protected readonly List<BufferWriter> sendQueues = new List<BufferWriter>();
        protected readonly List<BufferReader> receiveQueues = new List<BufferReader>();
        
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
            var pooled = BufferPool.GetWriter();
            var writer = pooled.writer;
            
            networkManager.messageManager.Serialize(message, ref writer);
            Send(in writer);
        }
        
        public unsafe void Send(in BufferWriter buffer)
        {
            var size = buffer.length;
            var writer = BufferPool.GetWriterInternal();
            writer.WriteBytes(buffer.GetUnsafePtr(), size);
            sendQueues.Add(writer);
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
            var count = receiveQueues.Count;
            for (var i = 0; i < count; i++)
            {
                var item = receiveQueues[i];
                networkManager.messageManager.ProcessMessage(this, ref item);
                item.Dispose();
            }
            
            receiveQueues.Clear();
        }
        
        internal virtual void ProcessSendMessageQueue()
        {
            foreach (var item in sendQueues)
            {
                Cache.ToArray(item, out var bytes);
                networkManager.connectionManager.Send(channelId, bytes, 0, item.length);
                BufferPool.Release(item);
            }
            
            sendQueues.Clear();
        }

        private void SendPing()
        {
            if (isLocalConnection)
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
            }
        }
        
        public void ReceivedMessage(byte[] payload, int offset, int count)
        {
            var reader = new BufferReader(payload, count, offset, Allocator.TempJob);
            receiveQueues.Add(reader);
        }
        
        public virtual void Disconnect()
        {
            networkManager.connectionManager.DisconnectChannel(channelId);
        }

        public virtual void Cleanup()
        {
            foreach (var item in sendQueues)
            {
                item.Dispose();
            }

            foreach (var item in receiveQueues)
            {
                item.Dispose();
            }
            
            playerObject = null;
            sendQueues.Clear();
            receiveQueues.Clear();
        }
        
        #if UNITY_EDITOR
        internal virtual void ToString(System.Text.StringBuilder stringBuilder)
        {
            stringBuilder.AppendFormat("channelId:{0}, playerObject:{1}, rtt:{2}", channelId, playerObject == null ? "0" : playerObject.networkObjectId, rtt);
        }
        #endif
    }
}