using Framework.Serialization;

namespace Framework.Netcode
{
    internal struct PongMessage : INetworkMessage
    {
        public float localTime;
        
        public void Serialize(BufferWriter writer)
        {
            writer.Write(localTime);
        }

        public bool Deserialize(NetworkConnection connection, BufferReader reader, in NetworkMessageContext context)
        {
            reader.Read(out localTime);
            return true;
        }

        public void Handle(NetworkConnection connection, in NetworkMessageContext context)
        {
            var rtt = context.networkManager.serverTime.time - localTime;
            if (rtt > 0)
            {
                connection.rttMovingAverage.AddValue(rtt);

#if UNITY_EDITOR || NETCODE_DUEBG
                NetworkDebug.SetValue("RTT", string.Format("{0:F1}ms", connection.rtt * 1000));
#endif
            }
        }
        
        public void Dispose()
        {
            
        }
    }
}