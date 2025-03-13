using System;
using Framework.Logger;
using UnityEngine;
using UnityEngine.Events;

namespace Framework.Netcode
{
    [Serializable]
    public class ServerAuthenticatedEvent : UnityEvent<NetworkConnectionToClient>
    {
        
    }
    
    public abstract class NetworkAuthenticator : MonoBehaviour
    {
        protected NetworkManager networkManager;
        public readonly ServerAuthenticatedEvent onServerAuthenticated = new ServerAuthenticatedEvent();
        public readonly UnityEvent onClientAuthenticated = new UnityEvent();
        
        public virtual void Initialize(NetworkManager networkManager)
        {
            this.networkManager = networkManager;
        }

#if UNITY_EDITOR
        private void Reset()
        {
            var manager = GetComponent<NetworkManager>();
            if (manager != null && !manager.hasAuthenticator)
            {
                UnityEditor.Undo.RecordObject(manager, "Assigned NetworkManager authenticator");
                manager.authenticator = this;
            }
        }
#endif

        public abstract void ClientAuthenticate();
        
        protected void ServerAuthenticated(NetworkConnectionToClient connection)
        {
            onServerAuthenticated.Invoke(connection);
        }

        protected void ServerDisconnect(NetworkConnectionToClient connection, string reason)
        {
            if (connection.isLocalConnection)
            {
                Log.Error("You cannot decline the host connection.");
                networkManager.Shutdown();
            }
            else
            {
                networkManager.DisconnectConnection(connection, reason);
            }
        }

        protected void ClientAuthenticated()
        {
            onClientAuthenticated.Invoke();
        }

        public virtual void Shutdown()
        {
            onServerAuthenticated.RemoveAllListeners();
            onClientAuthenticated.RemoveAllListeners();
            networkManager = null;
        }
    }
}