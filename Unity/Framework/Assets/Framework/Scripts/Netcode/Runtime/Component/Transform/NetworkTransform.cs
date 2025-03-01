using Framework.Serialization;
using UnityEngine;

namespace Framework.Netcode
{
    public class NetworkTransform : NetworkBehaviour
    {
        private Transform cachedTransform;
        private NetworkManager cachedNetworkManager;
        private NetworkTickSystem cachedTickSystem;

        public bool serverAuthoritative = true;
        public bool syncPosition = true;
        public bool syncRotation = true;
        public bool syncScale = true;
        public bool interpolate = true;
        
        public float positionThreshold = PositionThresholdDefault;
        
        [Range(0.00001f, 360f)]
        public float rotAngleThreshold = RotAngleThresholdDefault;

        public float scaleThreshold = ScaleThresholdDefault;
        
        /// <summary>
        /// The default position change threshold value.
        /// Any changes above this threshold will be replicated.
        /// </summary>
        public const float PositionThresholdDefault = 0.001f;

        /// <summary>
        /// The default rotation angle change threshold value.
        /// Any changes above this threshold will be replicated.
        /// </summary>
        public const float RotAngleThresholdDefault = 0.01f;

        /// <summary>
        /// The default scale change threshold value.
        /// Any changes above this threshold will be replicated.
        /// </summary>
        public const float ScaleThresholdDefault = 0.01f;

        private bool canCommit;
        private NetworkTransformState localAuthoritativeNetworkState;
        private readonly BufferedLinearInterpolatorState stateInterpolator = new BufferedLinearInterpolatorState();
        private Vector3 currentPosition = Vector3.zero;
        private Quaternion currentRotation = Quaternion.identity;
        private Vector3 currentScale = Vector3.one;
        private Vector3 targetPosition = Vector3.zero;
        private Quaternion targetRotation = Quaternion.identity;
        private Vector3 targetScale = Vector3.one;

        private void Awake()
        {
            cachedTransform = transform;
        }

        protected internal override void OnSpawn()
        {
            cachedNetworkManager = networkManager;
            cachedTickSystem = cachedNetworkManager.tickSystem;
        }

        protected internal override void OnDespawn()
        {
            UnregisterTick();
            canCommit = false;
            cachedTickSystem = null;
            cachedNetworkManager = null;
        }

        protected internal override void OnStartServer()
        {
            CheckCanCommit();
        }

        protected internal override void OnStopServer()
        {
            CheckCanCommit();
        }

        protected internal override void OnStartAuthority()
        {
            CheckCanCommit();
        }

        protected internal override void OnStopAuthority()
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
            cachedTickSystem.onTick += OnTick;
        }

        private void UnregisterTick()
        {
            if (cachedTickSystem != null)
            {
                cachedTickSystem.onTick -= OnTick;
            }
        }

        private void OnTick()
        {
            if (canCommit)
            {
                localAuthoritativeNetworkState.ClearForNextTick();
                ApplyTransformToNetworkState(ref localAuthoritativeNetworkState);
                if (!localAuthoritativeNetworkState.isTeleportingNextFrame && !localAuthoritativeNetworkState.isDirty)
                {
                    return;
                }
                
                CommitTransformMessage();
                localAuthoritativeNetworkState.isTeleportingNextFrame = false;
            }
        }

        private void CommitTransformMessage()
        {
            localAuthoritativeNetworkState.tick = cachedTickSystem.serverTime.tick;

            var message = new NetworkTransformMessage();
            message.networkObjectId = owner.networkObjectId;
            message.networkBehaviourId = GetBehaviourId();
            message.state = localAuthoritativeNetworkState;
            
            if (cachedNetworkManager.isServer)
            {
                cachedNetworkManager.networkServer.SendToObservers(owner, message);
            }
            else
            {
                cachedNetworkManager.networkClient.Send(message);
            }
        }
        
        protected override void OnSynchronizeNetworkBehaviour(BufferWriter writer, NetworkConnectionToClient targetConnection)
        {
            var state = new NetworkTransformState();
            state.tick = cachedTickSystem.serverTime.tick;
            state.isTeleportingNextFrame = true;
            ApplyTransformToNetworkState(ref state);
            state.Serialize(ref writer);
        }

        protected override void OnSynchronizeNetworkBehaviour(BufferReader reader)
        {
            var state = new NetworkTransformState();
            state.Deserialize(ref reader);

            ApplyTeleportingState(in state);
            
            localAuthoritativeNetworkState = state;
            localAuthoritativeNetworkState.isTeleportingNextFrame = false;
        }

        private void ApplyTransformToNetworkState(ref NetworkTransformState state)
        {
            if (syncPosition)
            {
                var position = cachedTransform.position;
                if (Vector3.SqrMagnitude(position - state.position) >= positionThreshold * positionThreshold)
                {
                    state.hasPosition = true;
                    state.isDirty = true;
                    state.position = position;
                }
            }

            if (syncRotation)
            {
                var rotation = cachedTransform.rotation;
                if (Quaternion.Angle(rotation, state.rotation) >= rotAngleThreshold)
                {
                    state.hasRotation = true;
                    state.isDirty = true;
                    state.rotation = rotation;
                }
            }

            if (syncScale)
            {
                var scale = cachedTransform.localScale;
                if (Vector3.SqrMagnitude(scale - state.scale) >= scaleThreshold * scaleThreshold)
                {
                    state.hasScale = true;
                    state.isDirty = true;
                    state.scale = scale;
                }
            }
        }
        
        internal void TransformStateUpdate(in NetworkTransformState state)
        {
            localAuthoritativeNetworkState = state;

            if (localAuthoritativeNetworkState.isTeleportingNextFrame)
            {
                ApplyTeleportingState(state);
            }
            else
            {
                OnNetworkStateChanged(state);
            }
        }

        private void OnNetworkStateChanged(in NetworkTransformState state)
        {
            if (!owner.isSpawned || canCommit)
            {
                return;
            }

            if (interpolate)
            {
                if (state.hasTransform)
                {
                    var position = targetPosition;
                    if (state.hasPosition)
                    {
                        position = state.position;
                        targetPosition = position;
                    }

                    var rotation = targetRotation;
                    if (state.hasRotation)
                    {
                        rotation = state.rotation;
                        targetRotation = rotation;
                    }

                    var scale = targetScale;
                    if (state.hasScale)
                    {
                        scale = state.scale;
                        targetScale = scale;
                    }

                    var time = new NetworkTime(cachedTickSystem.tickRate, state.tick);
                    stateInterpolator.AddBuffer(MoveSyncState.Create(position, rotation, scale), time.time);
                }
            }
        }

        private void ApplyTeleportingState(in NetworkTransformState state)
        {
            if (!state.isTeleportingNextFrame)
            {
                return;
            }

            if (state.hasPosition)
            {
                var position = state.position;
                currentPosition = position;
                targetPosition = position;

                transform.position = position;
            }

            if (state.hasRotation)
            {
                var rotation = state.rotation;
                currentRotation = rotation;
                targetRotation = rotation;
                
                transform.rotation = rotation;
            }
            
            if (state.hasScale)
            {
                var scale = state.scale;
                currentScale = scale;
                targetScale = scale;
                
                transform.localScale = scale;
            }

            if (interpolate)
            {
                var time = new NetworkTime(cachedTickSystem.tickRate, state.tick);
                stateInterpolator.ResetTo(MoveSyncState.Create(currentPosition, currentRotation, currentScale), time.time);
            }
        }

        private void Update()
        {
            if (!isSpawned || canCommit)
            {
                return;
            }

            UpdateInterpolation();
            ApplyAuthoritativeState();
        }

        private void UpdateInterpolation()
        {
            if (!interpolate)
            {
                return;
            }

            var serverTime = cachedTickSystem.serverTime;
            var ticksAgo = !IsServerAuthoritative() && !isServer ? 2 : 1;
            var renderTime = serverTime.TimeTicksAgo(ticksAgo);
            
            stateInterpolator.Update(Time.deltaTime, renderTime.time);
        }

        private void ApplyAuthoritativeState()
        {
            var adjustPosition = currentPosition;
            var adjustRotation = currentRotation;
            var adjustScale = currentScale;
            
            ref var state = ref localAuthoritativeNetworkState;
            if (interpolate)
            {
                var interpolatedValue = stateInterpolator.GetInterpolatedValue();
                if (state.hasPosition)
                {
                    adjustPosition = interpolatedValue.position;
                }

                if (state.hasRotation)
                {
                    adjustRotation = interpolatedValue.rotation;
                }
                
                if (state.hasScale)
                {
                    adjustScale = interpolatedValue.scale;
                }
            }
            else
            {
                if (state.hasPosition)
                {
                    adjustPosition = state.position;
                }

                if (state.hasRotation)
                {
                    adjustRotation = state.rotation;
                }
                
                if (state.hasScale)
                {
                    adjustScale = state.scale;
                }
            }

            if (state.hasPosition)
            {
                currentPosition = adjustPosition;
                cachedTransform.position = currentPosition;
            }

            if (state.hasRotation)
            {
                currentRotation = adjustRotation;
                cachedTransform.rotation = currentRotation;
            }
            
            if (state.hasScale)
            {
                currentScale = adjustScale;
                cachedTransform.localScale = currentScale;
            }
        }

        public void Teleport()
        {
            localAuthoritativeNetworkState.isTeleportingNextFrame = true;
        }
        
        public virtual bool IsServerAuthoritative()
        {
            return serverAuthoritative;
        }
    }
}