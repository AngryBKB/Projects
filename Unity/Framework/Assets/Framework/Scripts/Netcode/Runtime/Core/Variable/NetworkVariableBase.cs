using System;
using Framework.Logger;
using Framework.Serialization;

namespace Framework.Netcode
{
    public abstract class NetworkVariableBase : IDisposable
    {
        protected NetworkBehaviour networkBehaviour;
        public readonly NetworkVariableReadPermission readPermission;
        public readonly NetworkVariableWritePermission writePermission;
        private bool isDirty;

        public NetworkVariableBase(NetworkVariableReadPermission readPermission = NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission writePermission = NetworkVariableWritePermission.Server)
        {
            this.readPermission = readPermission;
            this.writePermission = writePermission;
        }

        public virtual void Initialize(NetworkBehaviour networkBehaviour)
        {
            this.networkBehaviour = networkBehaviour;
        }

        internal void MarkDirty()
        {
            if (isDirty)
            {
                return;
            }
            
            isDirty = true;

            if (isDirty)
            {
                MarkNetworkBehaviourDirty();
            }
        }

        internal void ResetDirty()
        {
            isDirty = false;
        }

        public virtual bool IsDirty()
        {
            return isDirty;
        }

        public bool CheckCanRead()
        {
            switch (readPermission)
            {
                default:
                case NetworkVariableReadPermission.Everyone:
                    return true;
                case NetworkVariableReadPermission.Owner:
                    return networkBehaviour.isOwned || networkBehaviour.isServer;
            }
        }

        public bool CheckCanRead(NetworkConnectionToClient targetConnection)
        {
            switch (readPermission)
            {
                default:
                case NetworkVariableReadPermission.Everyone:
                    return true;
                case NetworkVariableReadPermission.Owner:
                    return networkBehaviour.networkObject.ownerConnection == targetConnection || targetConnection.isLocalConnection;
            }
        }

        public bool CheckCanWrite()
        {
            switch (writePermission)
            {
                default:
                case NetworkVariableWritePermission.Server:
                    return networkBehaviour.isServer;
                case NetworkVariableWritePermission.Owner:
                    return networkBehaviour.isOwned || networkBehaviour.isServer && !networkBehaviour.networkObject.hasOwnerConnection;
            }
        }
        
        private void MarkNetworkBehaviourDirty()
        {
            if (networkBehaviour == null)
            {
                Log.Error("NetworkVariable is written to, but doesn't know its NetworkBehaviour yet.");
                return;
            }

            var networkObject = networkBehaviour.networkObject;
            if (networkObject == null)
            {
                Log.Error("networkObject is null");
                return;
            }

            var networkManager = networkObject.networkManager;
            if (networkManager == null)
            {
                Log.Error("networkManager is null.");
                return;
            }

            if (!networkManager.isListening)
            {
                Log.Error("NetworkManager is not running");
                return;
            }

            networkBehaviour.isDirty = true;
            networkManager.behaviourUpdater.MarkDirty(networkObject);
        }

        internal abstract void Write(BufferWriter writer);
        internal abstract void WriteDelta(BufferWriter writer);
        internal abstract void Read(BufferReader reader);
        internal abstract void ReadDelta(BufferReader reader);

        public virtual void Dispose()
        {
            
        }
    }
}