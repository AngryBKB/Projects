using System;
using System.Collections.Generic;
using Framework.Hash;
using Framework.Logger;
using Framework.Serialization;

namespace Framework.Netcode
{
    public class CustomMessageManager
    {
        private NetworkManager networkManager;

        public delegate void NamedMessageHandler(NetworkConnection connection, BufferReader reader);

        private readonly Dictionary<uint, NamedMessageHandler> namedMessageHandlers = new Dictionary<uint, NamedMessageHandler>();

        internal void Initialize(NetworkManager networkManager)
        {
            this.networkManager = networkManager;
        }

        public void RegisterNamedMessageHandler(string messageName, NamedMessageHandler handler)
        {
            var hash = NameToHash(messageName);
            RegisterNamedMessageHandler(hash, handler);
        }

        public void RegisterNamedMessageHandler(uint hash, NamedMessageHandler handler)
        {
            if (hash == 0)
            {
                throw new Exception($"Message name is invalid");
            }
            
            if (namedMessageHandlers.ContainsKey(hash))
            {
                throw new Exception("Message handler already registered");
            }
            
            namedMessageHandlers.Add(hash, handler);
        }
        
        public void UnregisterNamedMessageHandler(string messageName)
        {
            var hash = NameToHash(messageName);
            UnregisterNamedMessageHandler(hash);
        }
        
        public void UnregisterNamedMessageHandler(uint hash)
        {
            if (hash > 0)
            {
                namedMessageHandlers.Remove(hash);
            }
        }
        
        public void SendNamedMessage(NetworkConnection connection, string messageName, in BufferWriter writer)
        {
            var hash = NameToHash(messageName);
            SendNamedMessage(connection, hash, writer);
        }

        public void SendNamedMessage(NetworkConnection connection, uint hash, in BufferWriter writer)
        {
            using var message = new NamedMessage(hash, writer);
            connection.Send(message);
        }
        
        public void SendNamedMessageToServer(string messageName, in BufferWriter writer)
        {
            SendNamedMessage(networkManager.networkClient.connection, messageName, writer);
        }

        public void SendNamedMessageToServer(uint hash, in BufferWriter writer)
        {
            SendNamedMessage(networkManager.networkClient.connection, hash, writer);
        }

        public void SendNamedMessageToAll(string messageName, in BufferWriter writer, bool onlyReady = true, bool sendToLocal = false)
        {
            var hash = NameToHash(messageName);
            SendNamedMessageToAll(hash, writer, onlyReady, sendToLocal);
        }

        public void SendNamedMessageToAll(uint hash, in BufferWriter writer, bool onlyReady = true, bool sendToLocal = false)
        {
            using var message = new NamedMessage(hash, writer);
            networkManager.networkServer.SendToAll(message, onlyReady, sendToLocal);
        }
        
        public void HandleNamedMessage(NetworkConnection connection, uint hash, BufferReader reader)
        {
            if (namedMessageHandlers.TryGetValue(hash, out var handler))
            {
                handler.Invoke(connection, reader);
            }
            else
            {
                Log.WarningFormat("not exist NamedMessageHandler to handle:{0}", hash);
            }
        }

        public static uint NameToHash(string messageName)
        {
            return XXHash.ToUint32(messageName);
        }

        internal void Shutdown()
        {
            namedMessageHandlers.Clear();
            networkManager = null;
        }
    }
}