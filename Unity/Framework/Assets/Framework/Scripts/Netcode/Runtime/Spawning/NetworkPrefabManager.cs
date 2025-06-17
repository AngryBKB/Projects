using Framework.Logger;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Netcode
{
    public class NetworkPrefabManager
    {
        private readonly Dictionary<uint, NetworkObject> prefabMap = new Dictionary<uint, NetworkObject>();
        
        public void Initialize(NetworkManager networkManager)
        {
            InitializePrefabs(networkManager.networkConfig.prefabs);
            
            var prefabLists = networkManager.networkConfig.prefabsLists;
            if (prefabLists != null)
            {
                foreach (var prefabList in prefabLists)
                {
                    InitializePrefabs(prefabList.prefabs);
                }
            }
        }

        private void InitializePrefabs(List<GameObject> prefabs)
        {
            if (prefabs == null)
            {
                return;
            }
            
            foreach (var prefab in prefabs)
            {
                if (prefab == null || !prefab.TryGetComponent(out NetworkObject networkObject))
                {
                    Log.Error("Prefab field is not set or is not a NetworkObject", prefab);
                    continue;
                }
                
                prefabMap.Add(networkObject.assetId, networkObject);
            }
        }

        public bool TryGetPrefab(uint assetId, out NetworkObject prefab)
        {
            return prefabMap.TryGetValue(assetId, out prefab);
        }

        public void Shutdown()
        {
            prefabMap.Clear();
        }
    }
}