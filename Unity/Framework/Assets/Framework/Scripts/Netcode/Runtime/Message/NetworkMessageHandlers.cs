using System;
using System.Collections.Generic;
using Framework.Logger;
using Framework.Serialization;

namespace Framework.Netcode
{
    public static class NetworkMessageHandlers
    {
        internal static readonly Dictionary<Type, int> messageTypes = new Dictionary<Type, int>(10);
        internal static readonly List<MessageHandler> messageHandlers = new List<MessageHandler>(10);
        
        public delegate void MessageHandler(NetworkConnection connection, BufferReader reader, in NetworkMessageContext context, NetworkMessageManager messageManager);
        
        public static void RegisterMessageHandler<T>() where T : INetworkMessage, new()
        {
            var type = typeof(T);
            if (!messageTypes.ContainsKey(type))
            {
                messageTypes.Add(type, messageHandlers.Count);
                messageHandlers.Add(NetworkMessageManager.MessageHandle<T>);
            }
            else
            {
                Log.WarningFormat("already exist message type:{0}", type.FullName);
            }
        }
    }
}