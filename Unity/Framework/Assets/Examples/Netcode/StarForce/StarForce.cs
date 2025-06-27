using Framework.Netcode;
using UnityEngine;

namespace Examples.Netcode.StarForce
{
    public class StarForce : MonoBehaviour
    {
        [SerializeField]
        public NetworkManager networkManager;

        public static StarForce instance { get; private set; }
        
        private void Awake()
        {
            instance = this;
            networkManager.onServerCreatePlayer += OnServerCreatePlayer;
        }

        private static void OnServerCreatePlayer(NetworkConnectionToClient connection)
        {
            var player = connection.playerObject.GetComponent<Player>();
            player.SpawnAircraft();
        }
    }
}