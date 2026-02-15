using System.Collections.Generic;
using Framework.Netcode;
using UnityEngine;
using Framework.Serialization;
using Framework.Logger;

namespace Examples.Netcode.Pong
{
    public class NetworkManagerPong : NetworkManager
    {
        [Space]
        public BallPong ballPrefab;
        public Transform[] positions;

        [Range(1, 240)]
        public int frameRate = 60;

        private BallPong ball;
        private byte positionBit;
        private readonly Dictionary<NetworkConnection, int> usedPositions = new Dictionary<NetworkConnection, int>();

        protected override void OnAwake()
        {
            base.OnAwake();
            Application.targetFrameRate = frameRate;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (Application.isPlaying)
            {
                Application.targetFrameRate = frameRate;
            }
        }
#endif

        protected override void OnServerCreatePlayer(NetworkConnectionToClient connection)
        {
            Log.Debug(nameof(OnServerCreatePlayer));

            var player = connection.playerObject;

            var index = 0;
            var count = positions.Length;
            for (var i = 0; i < count; i++)
            {
                var flag = (ushort)(1 << i);
                if (!ByteUtility.GetBit(positionBit, flag))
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

            if (playerCount == 1)
            {
                StartGame();
            }
        }
        
        private void StartGame()
        {
            Log.Debug(nameof(StartGame));

            ball = Instantiate(ballPrefab);
            Spawn(ball);
        }

        protected override void OnServerDisconnected(NetworkConnectionToClient connection)
        {
            // if (ball != null)
            // {
            //     Despawn(ball.networkObject);
            //     ball = null;
            // }

            if (usedPositions.TryGetValue(connection, out var index))
            {
                ByteUtility.SetBit(ref positionBit, (ushort)(1 << index), false);
                usedPositions.Remove(connection);
            }
        }

        protected override void OnStartHost()
        {
            Log.Debug(nameof(OnStartHost));
        }

        protected override void OnStopHost()
        {
            Log.Debug(nameof(OnStopHost));
        }

        protected override void OnStartServer()
        {
            Log.Debug(nameof(OnStartServer));
        }

        protected override void OnStopServer()
        {
            Log.Debug(nameof(OnStopServer));
        }
        
        protected override void OnServerConnected(NetworkConnectionToClient connection)
        {
            Log.DebugFormat("{0}:{1}", nameof(OnServerConnected), connection.channelId);
        }
        
        protected override void OnStartClient()
        {
            Log.Debug(nameof(OnStartClient));
        }
        
        protected override void OnStopClient()
        {
            Log.Debug(nameof(OnStopClient));
        }
        
        protected override void OnClientConnected()
        {
            Log.Debug(nameof(OnClientConnected));
        }
        
        protected override void OnClientDisconnected()
        {
            Log.Debug(nameof(OnClientDisconnected));
        }

        protected override void OnClientCreatePlayer()
        {
            Log.Debug(nameof(OnClientCreatePlayer));
        }

        protected override void OnServerAuthenticated(NetworkConnectionToClient connection)
        {
            Log.Debug(nameof(OnServerAuthenticated));
        }

        protected override void OnClientAuthenticated()
        {
            Log.Debug(nameof(OnClientAuthenticated));
        }
    }
}