using System.Collections.Generic;
using Framework.Netcode;
using UnityEngine;
using Framework.Serialization;

namespace Examples.Netcode.Pong
{
    public class NetworkManagerPong : NetworkManager
    {
        [Space]
        public NetworkObject ballPrefab;
        public Transform[] positions;

        private BallPong ball;
        private byte positionBit;
        private readonly Dictionary<NetworkConnection, int> usedPositions = new Dictionary<NetworkConnection, int>();
        
        protected override void OnServerCreatePlayer(NetworkConnectionToClient connection)
        {
            var player = connection.playerObject;

            var index = 0;
            var count = positions.Length;
            for (var i = 0; i < count; i++)
            {
                var flag = (ushort)(1 << i);
                if (ByteUtility.GetBit(positionBit, flag))
                {
                    ByteUtility.SetBit(ref positionBit, flag, true);
                    usedPositions.Add(connection, i);
                    index = i;
                    break;
                }
            }
            
            var position = positions[index].position;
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

            if (usedPositions.TryGetValue(connection, out var index))
            {
                ByteUtility.SetBit(ref positionBit, (ushort)(1 << index), false);
                usedPositions.Remove(connection);
            }
        }
    }
}