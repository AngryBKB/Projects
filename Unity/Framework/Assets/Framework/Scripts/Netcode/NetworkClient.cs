namespace Framework.Netcode
{
    public class NetworkClient
    {
        internal int clientId = -1;
        internal bool isServer;
        internal bool isClient;
        public bool isConnected { get; internal set; }

        public bool isHost
        {
            get
            {
                return isClient && isServer;
            }
        }
        
        public void SetRole(bool isServer, bool isClient)
        {
            this.isServer = isServer;
            this.isClient = isClient;

            if (!isServer && !isClient)
            {
                clientId = -1;
            }
        }

        public void Clear()
        {
            clientId = -1;
            isServer = false;
            isClient = false;
            isConnected = false;
        }

        public override string ToString()
        {
            return string.Format("clientId:{0}, isServer:{1}, isClient:{2}, isConnected:{3}", clientId, isServer, isClient, isConnected);
        }
    }
}