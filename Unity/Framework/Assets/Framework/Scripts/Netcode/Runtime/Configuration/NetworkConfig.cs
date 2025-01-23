using System;

namespace Framework.Netcode
{
    [Serializable]
    public struct NetworkConfig
    {
        public int tickRate;
        public string ip;
        public int port;
        public byte[] connectionData;

        public NetworkPrefabsList prefabsList;
    }
}