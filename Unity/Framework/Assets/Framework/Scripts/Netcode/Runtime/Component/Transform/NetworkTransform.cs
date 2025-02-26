using Framework.Serialization;
using UnityEngine;

namespace Framework.Netcode
{
    public class NetworkTransform : NetworkBehaviour
    {
        private Transform cachedTransform;
        private NetworkManager cachedNetworkManager;

        [SerializeField]
        private NetworkVariable<int> variable = new NetworkVariable<int>(1);

        private bool canCommit;

        private void Awake()
        {
            cachedTransform = transform;
        }

        public override void OnSpawn()
        {
            cachedNetworkManager = networkManager;
        }

        public override void OnDespawn()
        {
            UnregisterTick();
            canCommit = false;
            cachedNetworkManager = null;
        }

        public override void OnStartServer()
        {
            CheckCanCommit();
            variable.value = 100;
        }

        public override void OnStopServer()
        {
            CheckCanCommit();
        }

        public override void OnStartAuthority()
        {
            CheckCanCommit();
        }

        public override void OnStopAuthority()
        {
            CheckCanCommit();
        }

        private void CheckCanCommit()
        {
            var oldCanCommit = canCommit;
            canCommit = IsServerAuthoritative() ? isServer : isOwned;

            if (oldCanCommit != canCommit)
            {
                if (canCommit)
                {
                    RegisterTick();
                }
                else
                {
                    UnregisterTick();
                }
            }
        }

        private void RegisterTick()
        {
            cachedNetworkManager.tickSystem.onTick += OnTick;
        }

        private void UnregisterTick()
        {
            if (cachedNetworkManager != null)
            {
                var tickSystem = cachedNetworkManager.tickSystem;
                if (tickSystem != null)
                {
                    tickSystem.onTick -= OnTick;
                }
            }
        }

        private void OnTick()
        {
            if (canCommit)
            {
                var message = new NetworkTransformMessage();
                message.networkObjectId = owner.networkObjectId;
                message.networkBehaviourId = GetBehaviourId();
                
                var state = new NetworkTransformState();
                ApplyTransformToNetworkState(ref state);

                message.state = state;
                
                if (cachedNetworkManager.isServer)
                {
                    cachedNetworkManager.networkServer.SendToObservers(owner, message);
                }
                else
                {
                    cachedNetworkManager.networkClient.Send(message);
                }
            }
        }

        protected override void OnSynchronizeNetworkBehaviour(BufferWriter writer)
        {
            var state = new NetworkTransformState();
            ApplyTransformToNetworkState(ref state);
            writer.Write(state);
        }

        protected override void OnSynchronizeNetworkBehaviour(BufferReader reader)
        {
            reader.Read(out NetworkTransformState state);
            Debug.LogErrorFormat("{0}, {1}, {2}", state.positionX, state.positionY, state.positionZ);
            TransformStateUpdate(state);
        }

        private void ApplyTransformToNetworkState(ref NetworkTransformState state)
        {
            state.hasPositionX = true;
            state.hasPositionY = true;
            state.hasPositionZ = true;

            var position = cachedTransform.position;
            state.positionX = position.x;
            state.positionY = position.y;
            state.positionZ = position.z;
        }
        
        internal void TransformStateUpdate(in NetworkTransformState state)
        {
            if (!owner.isSpawned || canCommit)
            {
                return;
            }

            if (state.hasPosition)
            {
                var position = cachedTransform.position;
                if (state.hasPositionX)
                {
                    position.x = state.positionX;
                }

                if (state.hasPositionY)
                {
                    position.y = state.positionY;
                }

                if (state.hasPositionZ)
                {
                    position.z = state.positionZ;
                }

                cachedTransform.position = position;
            }
        }

        protected virtual bool IsServerAuthoritative()
        {
            return true;
        }
    }
}