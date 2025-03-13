using System.Collections.Generic;
using Framework.Netcode;
using Framework.Serialization;

namespace Examples.Netcode
{
    public class BasicAuthenticator : NetworkAuthenticator
    {
        public string playerName;

        private readonly List<string> playerNames = new List<string>();
        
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
                var authenticator = (BasicAuthenticator)context.networkManager.authenticator;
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
                var authenticator = (BasicAuthenticator)context.networkManager.authenticator;
                authenticator.ClientAuthenticated();
            }
            
            public void Dispose()
            {
            }
        }

        private void HandleClientAuthenticate(NetworkConnectionToClient connection, in AuthRequestMessage message)
        {
            if (playerNames.Contains(message.playerName))
            {
                ServerDisconnect(connection, "Player name already exists");
            }
            else
            {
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

        public override void Shutdown()
        {
            playerNames.Clear();
            base.Shutdown();
        }
    }
}