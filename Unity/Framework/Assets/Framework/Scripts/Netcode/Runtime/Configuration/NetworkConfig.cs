using System;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Netcode
{
    [Serializable]
    public struct NetworkConfig
    {
        public int tickRate;
        public NetworkAuthenticator authenticator;
        public string ip;
        public int port;

        public bool autoCreatePlayer;
        public int maxPlayer;
        public GameObject playerPrefab;
        public List<GameObject> prefabs;
        public List<NetworkPrefabsList> prefabsLists;
    }
}