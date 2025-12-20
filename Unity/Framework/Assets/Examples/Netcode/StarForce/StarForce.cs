using Framework.Netcode;
using UnityEngine;

namespace Examples.Netcode.StarForce
{
    public class StarForce : MonoBehaviour
    {
        public static StarForce instance { get; private set; }
        
        private void Awake()
        {
            instance = this;
        }

        private void Start()
        {
            NetworkManager.Instance.onServerCreatePlayer += OnServerCreatePlayer;
        }

        private static void OnServerCreatePlayer(NetworkConnectionToClient connection)
        {
            var player = connection.playerObject.GetComponent<Player>();
            player.SpawnAircraft();
        }

        private void OnDestroy()
        {
            instance = null;
        }
    }
}