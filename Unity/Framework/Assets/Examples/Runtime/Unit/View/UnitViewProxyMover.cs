using Examples.Lockstep;
using Framework.Logger;
using Framework.Netcode;
using UnityEngine;

namespace Examples
{
    //SmoothSync
    public class UnitViewProxyMover : UnitViewMover
    {
#pragma warning disable CS0414
        private bool isTeleportedPositionThisTick;
        private bool isTeleportedRotationThisTick;
#pragma warning restore CS0414
        
        private readonly BufferedLinearInterpolatorTransform interpolatorTransform = new BufferedLinearInterpolatorTransform();
        
        [SerializeField, Min(0)]
        private float interpolationBackTime = 0.1f;

        private int serverSyncRate;
        private float serverTimeSec;
        private float lastServerTimeSecWasSet;
        private float desiredServerTimeOffset;
        private float currentServerTimeOffset;
        
        public float serverTime
        {
            get
            {
                return serverTimeSec + currentServerTimeOffset;
            }
        }

        public override void OnCreate(Unit u)
        {
            base.OnCreate(u);
            
            var position = unitTransform.position.ToVector3();
            var rotation = Quaternion.LookRotation(unitTransform.direction.ToVector3(), Vector3.up);
            interpolatorTransform.ResetTo(TransformSnapshot.Create(position, rotation, Vector3.one), 0);

            SetPositionAndRotation(position, rotation);
            unitTransform.onPositionTeleport += OnUnitPositionTeleport;
            unitTransform.onRotationTeleport += OnUniRotationTeleport;

            serverSyncRate = 1f / unit.world.deltaTime;

            var world = (LockstepWorld)unit.world;
            world.onStartTick += OnStartTick;
        }

        private void OnStartTick()
        {
            serverTimeSec = unit.world.time;
            desiredServerTimeOffset = 0;
            currentServerTimeOffset = 0;
        }

        private void OnUnitPositionTeleport()
        {
            isTeleportedPositionThisTick = true;
        }

        private void OnUniRotationTeleport()
        {
            isTeleportedRotationThisTick = true;
        }

        public override void OnAfterTick()
        {
            base.OnAfterTick();
            OnUnitMove();
        }

        private void OnUnitMove()
        {
            AddBuffer();
            isTeleportedPositionThisTick = false;
            isTeleportedRotationThisTick = false;

            if (unit.world.frame % serverSyncRate == 0)
            {
                SyncServerTime(unit.world.time);
            }
        }

        private void SyncServerTime(float time)
        {
            desiredServerTimeOffset = time - serverTimeSec;
            //Log.ErrorFormat("{0}:time:{1}, serverTimeSec:{2}, desiredServerTimeOffset:{3}, currentServerTimeOffset{4}", nameof(SyncServerTime), time, serverTimeSec, desiredServerTimeOffset, currentServerTimeOffset);
        }

        private void AddBuffer()
        {
            var position = unitTransform.position.ToVector3();
            var rotation = Quaternion.LookRotation(unitTransform.direction.ToVector3(), Vector3.up);
            var time = unit.world.time.ToFloat();

            //Log.ErrorFormat("Add BufferItem:{0}, {1}", position, time);
            interpolatorTransform.AddBuffer(TransformSnapshot.Create(position, rotation, Vector3.one), time);
        }

        public override void OnUpdate()
        {
            var deltaTime = Time.deltaTime;
            AdjustServerTime(deltaTime);
            
            var renderTime = serverTime - interpolationBackTime;

            interpolatorTransform.Update(renderTime);
            //var oldPosition = cachedTransform.position;
            
            var state = interpolatorTransform.GetInterpolatedValue();
            SetPositionAndRotation(state.position, state.rotation);

            //var speed = Vector3.Distance(oldPosition, state.position) / deltaTime;
            //Debug.LogWarningFormat("Speed:{0}", speed);
        }
        
        private void AdjustServerTime(float deltaTime)
        {
            serverTimeSec += deltaTime;
            var dif = desiredServerTimeOffset - currentServerTimeOffset;
            //Log.ErrorFormat("{0}:{1}", nameof(AdjustServerTime), dif);
            var difAbs = Mathf.Abs(dif);
            if (difAbs > 0)
            {
                if (difAbs > 0.2f)
                {
                    serverTimeSec += desiredServerTimeOffset;
                    currentServerTimeOffset = 0;
                    desiredServerTimeOffset = 0;
                    
                    Log.ErrorFormat("{0}:{1}", nameof(AdjustServerTime), dif);
                }
                else
                {
                    var deltaDif = deltaTime * 0.1f;
                    if (deltaDif >= difAbs)
                    {
                        currentServerTimeOffset = desiredServerTimeOffset;
                    }
                    else
                    {
                        currentServerTimeOffset += deltaDif * Mathf.Sign(dif);
                    }
                }
            }
        }

        private void SetPositionAndRotation(Vector3 position, Quaternion rotation)
        {
            cachedTransform.SetPositionAndRotation(position, rotation);
        }
    }
}