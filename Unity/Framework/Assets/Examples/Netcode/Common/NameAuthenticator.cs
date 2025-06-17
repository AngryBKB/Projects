using System.Collections.Generic;
using Framework.Netcode;
using Framework.Serialization;

namespace Examples.Netcode
{
    public class NameAuthenticator : NetworkAuthenticator
    {
        public string playerName;

        private readonly List<string> playerNames = new List<string>();
        private readonly Dictionary<NetworkConnectionToClient, string> playerNamesMap = new Dictionary<NetworkConnectionToClient, string>();
        
        public struct AuthRequestMessage : INetworkMessage
        {
            public string playerName;
            
            public void Serialize(BufferWriter writer)
            {
                writer.Write(playerName);
            }

            public bool Deserialize(NetworkConnection connection, BufferReader reader, in NetworkMessageContext context)
            {
                reader.Read(out playerName);
                return true;
            }

            public void Handle(NetworkConnection connection, in NetworkMessageContext context)
            {
                var authenticator = (NameAuthenticator)context.networkManager.authenticator;
                authenticator.HandleClientAuthenticate((NetworkConnectionToClient)connection, this);
            }
            
            public void Dispose()
            {
            }
        }
        
        public struct AuthResponseMessage : INetworkMessage
        {
            public void Serialize(BufferWriter writer)
            {
            }

            public bool Deserialize(NetworkConnection connection, BufferReader reader, in NetworkMessageContext context)
            {
                return true;
            }

            public void Handle(NetworkConnection connection, in NetworkMessageContext context)
            {
                var authenticator = (NameAuthenticator)context.networkManager.authenticator;
                authenticator.ClientAuthenticated();
            }
            
            public void Dispose()
            {
            }
        }

        public override void Initialize(NetworkManager networkManager)
        {
            base.Initialize(networkManager);
            networkManager.onServerDisconnectedEvent += OnServerDisconnected;
        }

        private void HandleClientAuthenticate(NetworkConnectionToClient connection, in AuthRequestMessage message)
        {
            if (playerNames.Contains(message.playerName))
            {
                ServerDisconnect(connection, "Player name already exists");
            }
            else
            {
                playerNamesMap.Add(connection, message.playerName);
                playerNames.Add(message.playerName);
                ServerAuthenticated(connection);
                
                using var response = new AuthResponseMessage();
                connection.Send(response);
            }
        }
        
        public override void ClientAuthenticate()
        {
            var message = new AuthRequestMessage();
            message.playerName = playerName;

            networkManager.networkClient.Send(message);
            
            message.Dispose();
        }

        private void OnServerDisconnected(NetworkConnectionToClient connection)
        {
            if (playerNamesMap.TryGetValue(connection, out var temp))
            {
                playerNamesMap.Remove(connection);
                playerNames.Remove(temp);
            }
        }

        public override void Shutdown()
        {
            playerNames.Clear();
            base.Shutdown();
        }
    }
}