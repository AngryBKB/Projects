using Framework.Netcode;
using UnityEngine;

namespace Examples.Netcode.Pong
{
    public class NetworkManagerPong : NetworkManager
    {
        [Space]
        public Transform[] positions;
        public NetworkObject ballPrefab;

        private BallPong ball;
        
        protected override void OnServerCreatePlayer(NetworkConnectionToClient connection)
        {
            var player = connection.playerObject;

            var position = positions[playerCount - 1].position;
            if (player.TryGetComponent(out PlayerPong playerPong))
            {
                playerPong.Teleport(position);
            }
            else
            {
                player.transform.position = position;
            }

            if (playerCount == networkConfig.maxPlayer)
            {
                StartGame();
            }
        }

        private void StartGame()
        {
            var ballObject = Instantiate(ballPrefab);
            ball = ballObject.GetComponent<BallPong>();
            Spawn(ballObject);
        }

        protected override void OnServerDisconnected(NetworkConnectionToClient connection)
        {
            if (ball != null)
            {
                Despawn(ball.networkObject);
                ball = null;
            }
        }
    }
}