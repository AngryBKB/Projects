using System.Collections.Generic;
using Framework.Serialization;
using UnityEngine;

namespace Framework.Netcode
{
    [DefaultExecutionOrder(100000)]
    public class NetworkTransform : NetworkBehaviour
    {
        [SerializeField]
        private bool serverAuthoritative = true;
        
        [Space]
        public bool syncPosition = true;
        
        [Min(0)]
        public float positionThreshold = PositionThresholdDefault;

        [Space]
        public bool syncRotation = true;

        [Range(0.00001f, 360f)]
        public float rotAngleThreshold = RotAngleThresholdDefault;

        [Space]
        public bool syncScale;
        
        [Min(0)]
        public float scaleThreshold = ScaleThresholdDefault;
        
        [Space]
        public bool interpolate = true;
        
        [Min(0)]
        public float interpolateBackTime = 0.1f;

        [Range(0, 1)]
        public float positionLerpSpeed = 0.85f;
        
        [Range(0, 1)]
        public float rotationLerpSpeed = 0.85f;
        
        [Range(0, 1)]
        public float scaleLerpSpeed = 0.85f;

#if UNITY_EDITOR
        private readonly List<Vector3> syncedPositions = new List<Vector3>(1024);
        public bool drawGizmo;
#endif
        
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

        private Transform cachedTransform;
        private NetworkManager cachedNetworkManager;
        private NetworkTickSystem cachedTickSystem;
        
        private bool canCommitTransform;
        private NetworkTransformState localAuthoritativeNetworkState;
        private readonly BufferedLinearInterpolatorTransform interpolatorTransform = new BufferedLinearInterpolatorTransform();
        private Vector3 currentPosition = Vector3.zero;
        private Quaternion currentRotation = Quaternion.identity;
        private Vector3 currentScale = Vector3.one;
        private Vector3 targetPosition = Vector3.zero;
        private Quaternion targetRotation = Quaternion.identity;
        private Vector3 targetScale = Vector3.one;
        private float positionThresholdSqr;
        private float scaleThresholdSqr;

        private bool canTick;

        private void Awake()
        {
            cachedTransform = transform;
            positionThresholdSqr = positionThreshold * positionThreshold;
            scaleThresholdSqr = scaleThreshold * scaleThreshold;
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            if (Application.isPlaying)
            {
                positionThresholdSqr = positionThreshold * positionThreshold;
                scaleThresholdSqr = scaleThreshold * scaleThreshold;
            }
        }
#endif

        protected internal override void OnSpawn()
        {
            cachedNetworkManager = networkManager;
            cachedTickSystem = cachedNetworkManager.tickSystem;
        }

        protected internal override void OnDespawn()
        {
            UnregisterTick();
            canCommitTransform = false;
            cachedTickSystem = null;
            cachedNetworkManager = null;
        }

        protected internal override void OnStartServer()
        {
            CheckCanCommit();
            
            currentPosition = cachedTransform.position;
            targetPosition = currentPosition;
            
            currentRotation = cachedTransform.rotation;
            targetRotation = currentRotation;
            
            currentScale = cachedTransform.localScale;
            targetScale = currentScale;
            
            ResetToInterpolator(cachedTickSystem.serverTime.tick);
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
            var oldCanCommitTransform = canCommitTransform;
            canCommitTransform = IsServerAuthoritative() ? isServer : isOwned;

            if (oldCanCommitTransform != canCommitTransform)
            {
                if (canCommitTransform)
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
            canTick = true;
        }

        private void TryCommitTransform()
        {
            if (!canCommitTransform || !canTick)
            {
                return;
            }

            canTick = false;
            CommitTransform();
        }

        private void CommitTransform()
        {
            localAuthoritativeNetworkState.ClearForNextTick();
            ApplyTransformToNetworkState(ref localAuthoritativeNetworkState);
            if (!localAuthoritativeNetworkState.isTeleportingNextFrame && !localAuthoritativeNetworkState.isDirty)
            {
                return;
            }

            CommitTransformMessage();
            localAuthoritativeNetworkState.isTeleportingNextFrame = false;

#if UNITY_EDITOR
            syncedPositions.Add(cachedTransform.position);
#endif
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

            localAuthoritativeNetworkState = state;
            ApplyTeleportingState(in localAuthoritativeNetworkState);
            localAuthoritativeNetworkState.isTeleportingNextFrame = false;
        }

        private void ApplyTransformToNetworkState(ref NetworkTransformState state)
        {
            if (syncPosition)
            {
                var position = cachedTransform.position;
                if (Vector3.SqrMagnitude(position - state.position) >= positionThresholdSqr)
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
                if (Vector3.SqrMagnitude(scale - state.scale) >= scaleThresholdSqr)
                {
                    state.hasScale = true;
                    state.isDirty = true;
                    state.scale = scale;
                }
            }
        }
        
        internal void TransformStateUpdate(in NetworkTransformState state)
        {
            if (!state.isTeleportingNextFrame && state.tick < localAuthoritativeNetworkState.tick)
            {
                return;
            }

            localAuthoritativeNetworkState.Merge(in state);

            if (localAuthoritativeNetworkState.isTeleportingNextFrame)
            {
                ApplyTeleportingState(in localAuthoritativeNetworkState);
                localAuthoritativeNetworkState.isTeleportingNextFrame = false;
            }
            else
            {
                OnNetworkStateChanged(in localAuthoritativeNetworkState);
            }

#if UNITY_EDITOR
            if (localAuthoritativeNetworkState.hasPosition)
            {
                syncedPositions.Add(localAuthoritativeNetworkState.position);
            }
#endif
        }

        private void OnNetworkStateChanged(in NetworkTransformState state)
        {
            if (!owner.isSpawned || canCommitTransform)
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
                    interpolatorTransform.AddBuffer(TransformSnapshot.Create(position, rotation, scale), time.time);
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

            ResetToInterpolator(state.tick);
        }

        private void ResetToInterpolator(int tick)
        {
            if (!interpolate)
            {
                return;
            }
            
            var time = new NetworkTime(cachedTickSystem.tickRate, tick);
            interpolatorTransform.ResetTo(TransformSnapshot.Create(currentPosition, currentRotation, currentScale), time.time);
        }
        
        private void Update()
        {
            if (!isSpawned || canCommitTransform)
            {
                return;
            }
            
            UpdateInterpolation();
            ApplyAuthoritativeState();
        }

        private void LateUpdate()
        {
            if (!isSpawned)
            {
                return;
            }
            
            TryCommitTransform();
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
            
            interpolatorTransform.Update(renderTime.time - interpolateBackTime);
        }

        private void ApplyAuthoritativeState()
        {
            var adjustPosition = currentPosition;
            var adjustRotation = currentRotation;
            var adjustScale = currentScale;
            
            ref var state = ref localAuthoritativeNetworkState;
            if (interpolate)
            {
                var interpolatedValue = interpolatorTransform.GetInterpolatedValue();
                if (state.hasPosition)
                {
                    adjustPosition = Vector3.Lerp(adjustPosition, interpolatedValue.position, positionLerpSpeed);
                }

                if (state.hasRotation)
                {
                    adjustRotation = Quaternion.Lerp(adjustRotation, interpolatedValue.rotation, rotationLerpSpeed);
                }
                
                if (state.hasScale)
                {
                    adjustScale = Vector3.Lerp(adjustScale, interpolatedValue.scale, scaleLerpSpeed);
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

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            DrawGizmos();
        }

        private void OnDrawGizmosSelected()
        {
            DrawGizmos();
        }

        private void DrawGizmos()
        {
            if (!Application.isPlaying || !drawGizmo || networkManager == null)
            {
                return;
            }
            
            Gizmos.color = Color.red;

            var tickRate = networkManager.serverTime.tickRate;
            var maxDrawCount = tickRate * (1 + interpolateBackTime);
            
            var count = syncedPositions.Count;
            if (count > 1)
            {
                count -= 1;
                for (var i = 0; i < count; i++)
                {
                    var from = syncedPositions[i];
                    var to = syncedPositions[i + 1];
                        
                    Gizmos.DrawLine(from, to);
                    Gizmos.DrawWireSphere(from, 0.5f);
                }
                
                if (count > maxDrawCount)
                {
                    syncedPositions.RemoveAt(0);
                }
            }
        }
#endif
    }
}