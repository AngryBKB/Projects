using System;
using System.Collections.Generic;
using Framework.Logger;
using Framework.Serialization;
using UnityEngine;

namespace Framework.Netcode
{
    public abstract class NetworkBehaviour : MonoBehaviour
    {
        //il post will make this `public`
        [NonSerialized]
        internal NetworkObject owner;
        
        [NonSerialized]
        internal byte behaviourId;
        
        [NonSerialized]
        internal bool isDirty;

        //il post will make this `protected`
        internal int rpcStage = 0;
        
        //il post will make this `protected`
        internal RpcContext rpcContext = new RpcContext();

        //il post will make this `protected`
        internal readonly List<NetworkVariableBase> networkVariables = new List<NetworkVariableBase>();

        //il post will make this `protected`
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
        protected virtual void OnValidate()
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

        internal bool SynchronizeNetworkBehaviour(BufferWriter writer, NetworkConnectionToClient targetConnection)
        {
            var position = writer.position;
            writer.Write(behaviourId);

            var startPosition = writer.position;
            
            SynchronizeNetworkVariables(writer, targetConnection);
            OnSynchronizeNetworkBehaviour(writer, targetConnection);

            if (writer.position == startPosition)
            {
                writer.Truncate(position);
                return false;
            }

            return true;
        }
        
        private void SynchronizeNetworkVariables(BufferWriter writer, NetworkConnectionToClient targetConnection)
        {
            var count = networkVariables.Count;
            if (count == 0)
            {
                return;
            }

            var position = writer.position;
            
            var writeCount = 0;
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
                writer.Truncate(position);
                return;
            }

            var endPosition = writer.position;
            writer.Seek(position);
            writer.Write(writeCount);
            writer.Seek(endPosition);
        }

        protected virtual void OnSynchronizeNetworkBehaviour(BufferWriter writer, NetworkConnectionToClient targetConnection)
        {
            
        }

        internal void SynchronizeNetworkBehaviour(BufferReader reader)
        {
            SynchronizeNetworkVariables(reader);
            OnSynchronizeNetworkBehaviour(reader);
        }
        
        private void SynchronizeNetworkVariables(BufferReader reader)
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

        protected virtual void OnSynchronizeNetworkBehaviour(BufferReader reader)
        {
            
        }
        
        internal bool UpdateNetworkVariablesTo(BufferWriter writer, NetworkConnectionToClient targetConnection = null)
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
            writer.Write(behaviourId);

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

                    if (owner.ownerConnection == targetConnection && networkVariable.writePermission == NetworkVariableWritePermission.Owner)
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
                writer.Truncate(position);
                return false;
            }
            
            position = writer.position;
            writer.Seek(countPosition);
            writer.Write(writeCount);
            writer.Seek(position);
            return true;
        }

        internal void UpdateNetworkVariables(BufferReader reader, bool markDirty)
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

        internal void ResetNetworkBehaviourDirty()
        {
            isDirty = false;
            foreach (var networkVariable in networkVariables)
            {
                networkVariable.ResetDirty();
            }
        }

        //il post will make this `protected`
        internal BufferWriter StartClientRpc()
        {
            return StartRpc();
        }

        //il post will make this `protected`
        internal void EndClientRpc(ref BufferWriter writer, uint methodId, bool sendToLocal, bool sendToOwner)
        {
            using var message = new RpcMessage(new RpcMetadata(owner.networkObjectId, behaviourId, methodId), writer);
            networkManager.networkServer.SendToObservers(owner, in message, sendToLocal:sendToLocal, sendToOwner:sendToOwner);
            
            BufferPool.Release(writer);
        }

        //il post will make this `protected`
        internal BufferWriter StartServerRpc()
        {
            return StartRpc();
        }

        //il post will make this `protected`
        internal void EndServerRpc(ref BufferWriter writer, uint methodId)
        {
            if (!networkManager.networkClient.isReady)
            {
                return;
            }
            
            using var message = new RpcMessage(new RpcMetadata(owner.networkObjectId, behaviourId, methodId), writer);
            networkManager.networkClient.Send(in message);
            
            BufferPool.Release(writer);
        }
        
        //il post will make this `protected`
        internal BufferWriter StartTargetRpc()
        {
            return StartRpc();
        }

        //il post will make this `protected`
        internal void EndTargetRpc(ref BufferWriter writer, uint methodId, bool sendToLocal)
        {
            if (!owner.hasOwnerConnection)
            {
                Log.Error($"TargetRpc can't be sent because it was given a null connection. Make sure {name} is owned by a connection, or if you pass a connection manually then make sure it's not null. For example, TargetRpcs can be called on Player/Pet which are owned by a connection. However, they can not be called on Monsters/Npcs which don't have an owner connection.", gameObject);
                return;
            }
            
            var connection = owner.ownerConnection;
            if (!connection.isReady)
            {
                return;
            }
            
            if (connection.isLocalConnection && !sendToLocal)
            {
                return;
            }

            using var message = new RpcMessage(new RpcMetadata(owner.networkObjectId, behaviourId, methodId), writer);
            connection.Send(in message);
            
            BufferPool.Release(writer);
        }

        private BufferWriter StartRpc()
        {
            var writer = BufferPool.GetWriterInternal();
            return writer;
        }

        public void Despawn()
        {
            owner.Despawn();
        }
        
        public byte GetBehaviourId()
        {
            return behaviourId;
        }
        
        public virtual uint GetHash()
        {
            return 0;
        }

        #region Event

        protected internal virtual void OnSpawn()
        {
        }

        protected internal virtual void OnDespawn()
        {
        }

        protected internal virtual void OnStartHost()
        {
        }

        protected internal virtual void OnStopHost()
        {
        }

        protected internal virtual void OnStartServer()
        {
        }

        protected internal virtual void OnStopServer()
        {
        }

        protected internal virtual void OnStartClient()
        {
        }

        protected internal virtual void OnStopClient()
        {
        }

        protected internal virtual void OnStartLocalPlayer()
        {
        }

        protected internal virtual void OnStopLocalPlayer()
        {
        }

        protected internal virtual void OnStartAuthority()
        {
        }

        protected internal virtual void OnStopAuthority()
        {
        }

        #endregion

        internal void Clear()
        {
            rpcStage = 0;
            ResetNetworkBehaviourDirty();
        }
        
        private void OnDestroy()
        {
            foreach (var variable in networkVariables)
            {
                variable.Dispose();
            }
            
            networkVariables.Clear();
        }
    }
}