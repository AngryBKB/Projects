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

        private void OnServerCreatePlayer(NetworkConnectionToClient connection)
        {
            var player = connection.playerObject.GetComponent<Player>();
            var aircraft = Instantiate(player.aircraft);
            aircraft.transform.position = new Vector3(0, 1, 0);
            networkManager.Spawn(aircraft, connection);

            player.SetControlledAircraft(aircraft);
        }
    }
}