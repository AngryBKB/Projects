using System.Collections.Generic;
using Framework.Logger;
using Framework.Serialization;
using UnityEngine;

namespace Framework.Netcode
{
    public abstract class NetworkBehaviour : MonoBehaviour
    {
        internal NetworkObject owner;
        internal byte componentIndex;
        internal bool isDirty;

        //il post will make thid `protected`
        internal int rpcStage = 0;
        
        //il post will make thid `protected`
        internal RpcContext rpcContext = new RpcContext();

        //il post will make this `protected`
        internal readonly List<NetworkVariableBase> networkVariables = new List<NetworkVariableBase>();

        //il post will make thid `protected`
        internal struct RpcContext
        {
            public NetworkConnection sendConnection;

            public void Clear()
            {
                sendConnection = null;
            }
        }
        
        public NetworkObject networkObject
        {
            get
            {
                return owner;
            }
        }

        public NetworkManager networkManager
        {
            get
            {
                return owner.networkManager;
            }
        }
        
        public bool isSpawned
        {
            get { return owner.isSpawned; }
        }

        public bool isServer
        {
            get { return owner.isServer; }
        }

        public bool isClient
        {
            get { return owner.isClient; }
        }

        public bool isOwned
        {
            get { return owner.isOwned; }
        }

        public bool isPlayerObject
        {
            get { return owner.isPlayerObject; }
        }

        public bool isLocalPlayer
        {
            get { return owner.isLocalPlayer; }
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (Application.isPlaying)
            {
                return;
            }

            if (!TryGetComponent(out NetworkObject parent))
            {
                parent = GetComponentInParent<NetworkObject>(true);
                if (parent == null)
                {
                    Log.Error($"{GetType()} on {name} requires a NetworkObject. Please add a NetworkObject component to {name} or it's parents.", this);
                }
            }
        }
#endif

        internal void Initialize()
        {
            InitializeVariables();
            InitializeRpcs();
        }
        
        //il post will make this `protected`
        internal virtual void InitializeVariables()
        {
            
        }

        //il post will make this `protected`
        internal virtual void InitializeRpcs()
        {
            
        }
        
        internal bool SynchronizeNetworkVariableData(BufferWriter writer, NetworkConnectionToClient targetConnection)
        {
            var count = networkVariables.Count;
            if (count == 0)
            {
                return false;
            }

            var position = writer.position;
            writer.Write(componentIndex);

            var writeCount = 0;
            var countPosition = writer.position;
            writer.Write(writeCount);
            
            for (var i = 0; i < count; i++)
            {
                var networkVariable = networkVariables[i];
                if (!networkVariable.CheckCanRead(targetConnection))
                {
                    continue;
                }

                writer.Write(i);
                networkVariable.Write(writer);
                writeCount += 1;
            }

            if (writeCount == 0)
            {
                writer.Seek(position);
                return false;
            }

            position = writer.position;
            writer.Seek(countPosition);
            writer.Write(writeCount);
            writer.Seek(position);
            return true;
        }
        
        internal void SynchronizeNetworkVariableData(BufferReader reader)
        {
            var count = networkVariables.Count;
            if (count == 0)
            {
                return;
            }

            reader.Read(out count);
            for (var i = 0; i < count; i++)
            {
                reader.Read(out int index);
                var networkVariable = networkVariables[index];
                networkVariable.Read(reader);
            }
        }

        internal bool UpdateNetworkVariableTo(BufferWriter writer, NetworkConnectionToClient targetConnection = null)
        {
            if (!isDirty)
            {
                return false;
            }
            
            var count = networkVariables.Count;
            if (count == 0)
            {
                return false;
            }

            var position = writer.position;
            writer.Write(componentIndex);

            var writeCount = 0;
            var countPosition = writer.position;
            writer.Write(writeCount);
            
            for (var i = 0; i < count; i++)
            {
                var networkVariable = networkVariables[i];
                if (!networkVariable.IsDirty())
                {
                     continue;   
                }

                if (targetConnection != null)
                {
                    if (!networkVariable.CheckCanRead(targetConnection))
                    {
                        continue;
                    }

                    if (networkObject.ownerConnection == targetConnection && networkVariable.writePermission == NetworkVariableWritePermission.Owner)
                    {
                        continue;
                    }
                }

                writer.Write(i);
                networkVariable.WriteDelta(writer);
                writeCount += 1;
            }

            if (writeCount == 0)
            {
                writer.Seek(position);
                return false;
            }
            
            position = writer.position;
            writer.Seek(countPosition);
            writer.Write(writeCount);
            writer.Seek(position);
            return true;
        }

        internal void UpdateNetworkVariable(BufferReader reader, bool markDirty)
        {
            var count = networkVariables.Count;
            if (count == 0)
            {
                return;
            }

            reader.Read(out count);
            for (var i = 0; i < count; i++)
            {
                reader.Read(out int index);
                var networkVariable = networkVariables[index];
                networkVariable.ReadDelta(reader);

                if (markDirty)
                {
                    networkVariable.MarkDirty();
                }
            }
        }

        internal void ResetNetworkVariablesDirty()
        {
            foreach (var networkVariable in networkVariables)
            {
                isDirty = false;
                networkVariable.ResetDirty();
            }
        }

        //il post will make this `protected`
        internal BufferWriter StartClientRpc()
        {
            var writer = BufferPool.GetWriter();
            return writer.writer;
        }

        //il post will make this `protected`
        internal void EndClientRpc(ref BufferWriter writer, uint methodId, bool sendToLocal)
        {
            var message = new ClientRpcMessage();
            message.metadata = new RpcMetadata() { networkObjectId = networkObject.networkObjectId, networkBehaviourId = componentIndex, methodId = methodId };
            message.bufferWriter = writer;
            networkManager.networkServer.SendToObservers(networkObject, in message, sendToLocal:sendToLocal);
            
            message.Dispose();
            BufferPool.Release(writer);
        }

        //il post will make this `protected`
        internal BufferWriter StartServerRpc()
        {
            var writer = BufferPool.GetWriter();
            return writer.writer;
        }

        //il post will make this `protected`
        internal void EndServerRpc(ref BufferWriter writer, uint methodId)
        {
            var message = new ServerRpcMessage();
            message.metadata = new RpcMetadata() { networkObjectId = networkObject.networkObjectId, networkBehaviourId = componentIndex, methodId = methodId };
            message.bufferWriter = writer;
            networkManager.networkClient.Send(in message);
            
            message.Dispose();
            BufferPool.Release(writer);
        }
        
        //il post will make this `protected`
        internal virtual uint GetHash()
        {
            return 0;
        }

        #region Event

        public virtual void OnSpawn()
        {
        }

        public virtual void OnDespawn()
        {
        }

        public virtual void OnStartHost()
        {
        }

        public virtual void OnStopHost()
        {
        }

        public virtual void OnStartServer()
        {
        }

        public virtual void OnStopServer()
        {
        }

        public virtual void OnStartClient()
        {
        }

        public virtual void OnStopClient()
        {
        }

        public virtual void OnStartLocalPlayer()
        {
        }

        public virtual void OnStopLocalPlayer()
        {
        }

        public virtual void OnStartAuthority()
        {
        }


        public virtual void OnStopAuthority()
        {
        }

        #endregion
    }
}