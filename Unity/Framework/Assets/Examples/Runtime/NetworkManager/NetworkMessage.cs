using System.Collections.Generic;
using Framework.Core.Game;
using Framework.Network;

namespace Examples
{
    [Message(MessageCode.Network.ConnectionRequest)]
    public class ConnectionRequestMessage : IMessage
    {
        public byte[] connectionData;
    }

    [Message(MessageCode.Network.ConnectionResponse)]
    public class ConnectionResponseMessage : IMessage
    {
        public int clientId;
        public int tick;
        public List<int> connectedClientIds;
    }
    
    [Message(MessageCode.Network.ClientConnectedMessage)]
    public class ClientConnectedMessage : IMessage
    {
        public int clientId;
    }

    [Message(MessageCode.Network.ClientDisconnectedMessage)]
    public class ClientDisconnectedMessage : IMessage
    {
        public int clientId;
    }
    
    [Message(MessageCode.Network.TimeSyncMessage)]
    public class TimeSyncMessage : IMessage
    {
        public int tick;
    }

    [Message(MessageCode.Network.DisconnectReasonMessage)]
    public class DisconnectReasonMessage : IMessage
    {
        public string reason;
    }

    [MessageHandler(MessageCode.Network.ConnectionRequest)]
    [MessageHandler(MessageCode.Network.ConnectionResponse)]
    [MessageHandler(MessageCode.Network.ClientConnectedMessage)]
    [MessageHandler(MessageCode.Network.ClientDisconnectedMessage)]
    [MessageHandler(MessageCode.Network.TimeSyncMessage)]
    [MessageHandler(MessageCode.Network.DisconnectReasonMessage)]
    public class NetworkMessageHandler : IMessageHandler
    {
        public void Run(Session session, ushort code, IMessage message)
        {
            var sessionHandleComponent = session.GetComponent<NetworkSessionHandleComponent>();
            var networkManager = sessionHandleComponent.networkManager;
            if (networkManager == null)
            {
                return;
            }
            
            switch (code)
            {
                case MessageCode.Network.ConnectionRequest:
                    sessionHandleComponent.Handle((ConnectionRequestMessage) message);
                    break;
                case MessageCode.Network.ConnectionResponse:
                    sessionHandleComponent.Handle((ConnectionResponseMessage) message);
                    break;
                case MessageCode.Network.ClientConnectedMessage:
                    sessionHandleComponent.Handle((ClientConnectedMessage) message);
                    break;
                case MessageCode.Network.ClientDisconnectedMessage:
                    sessionHandleComponent.Handle((ClientDisconnectedMessage) message);
                    break;
                case MessageCode.Network.TimeSyncMessage:
                    sessionHandleComponent.Handle((TimeSyncMessage) message);
                    break;
                case MessageCode.Network.DisconnectReasonMessage:
                    sessionHandleComponent.Handle((DisconnectReasonMessage) message);
                    break;
            }
        }
    }
}