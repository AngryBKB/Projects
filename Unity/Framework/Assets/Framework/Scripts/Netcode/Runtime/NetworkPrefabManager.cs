using System;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Netcode
{
    public class NetworkPrefabManager
    {
        private readonly Dictionary<uint, GameObject> prefabMap = new Dictionary<uint, GameObject>();
        
        public void Initialize(NetworkManager networkManager)
        {
            var prefabList = networkManager.networkConfig.prefabsList;
            foreach (var prefab in prefabList.prefabs)
            {
                if (!prefab.TryGetComponent(out NetworkObject networkObject))
                {
                    throw new InvalidOperationException($"Prefab field is not set or is not a {nameof(NetworkObject)}");
                }
                
                prefabMap.Add(networkObject.globalObjectIdHash, prefab);
            }
        }

        public bool TryGetPrefab(uint globalObjectIdHash, out GameObject prefab)
        {
            return prefabMap.TryGetValue(globalObjectIdHash, out prefab);
        }
    }
}