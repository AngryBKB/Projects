using Framework.Logger;
using System.Collections.Generic;

namespace Framework.Netcode
{
    public class NetworkPrefabManager
    {
        private readonly Dictionary<uint, NetworkObject> prefabMap = new Dictionary<uint, NetworkObject>();
        
        public void Initialize(NetworkManager networkManager)
        {
            var prefabLists = networkManager.networkConfig.prefabsLists;
            foreach (var prefabList in prefabLists)
            {
                foreach (var prefab in prefabList.prefabs)
                {
                    if (!prefab.TryGetComponent(out NetworkObject networkObject))
                    {
                        Log.ErrorFormat("Prefab field is not set or is not a {0}", nameof(NetworkObject));
                        continue;
                    }
                
                    prefabMap.Add(networkObject.assetId, networkObject);
                }
            }
        }

        public bool TryGetPrefab(uint assetId, out NetworkObject prefab)
        {
            return prefabMap.TryGetValue(assetId, out prefab);
        }
    }
}