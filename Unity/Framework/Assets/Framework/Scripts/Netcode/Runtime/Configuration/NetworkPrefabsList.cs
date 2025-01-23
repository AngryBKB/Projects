using System.Collections.Generic;
using UnityEngine;

namespace Framework.Netcode
{
    [CreateAssetMenu(fileName = "NetworkPrefabsList", menuName = "Framework/Netcode/Network Prefabs List")]
    public class NetworkPrefabsList : ScriptableObject
    {
        public List<GameObject> prefabs;
    }
}