using Framework.Logger;
using UnityEngine;

namespace Examples
{
    //SmoothSync
    public class UnitViewProxyMover : UnitViewMover
    {
        private bool isTeleportedPositionThisTick;
        private bool isTeleportedRotationThisTick;
        
        private readonly BufferedLinearInterpolatorVector3 positionInterpolator = new BufferedLinearInterpolatorVector3();
        private readonly BufferedLinearInterpolatorQuaternion rotationInterpolator = new BufferedLinearInterpolatorQuaternion();
        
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
            positionInterpolator.ResetTo(position, 0);

            var rotation = Quaternion.LookRotation(unitTransform.direction.ToVector3(), Vector3.up);
            positionInterpolator.ResetTo(position, 0);

            SetPositionAndRotation(position, rotation);
            unitTransform.onPositionTeleport += OnUnitPositionTeleport;
            unitTransform.onRotationTeleport += OnUniRotationTeleport;

            serverSyncRate = 1f / unit.world.deltaTime;
        }

        private void OnUnitPositionTeleport()
        {
            isTeleportedPositionThisTick = true;
        }

        private void OnUniRotationTeleport()
        {
            isTeleportedRotationThisTick = true;
        }

        protected override void OnAfterTick()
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
            Log.Error("{0}:time:{1}, serverTimeSec:{2}, desiredServerTimeOffset:{3}, currentServerTimeOffset{4}", nameof(SyncServerTime), time, serverTimeSec, desiredServerTimeOffset, currentServerTimeOffset);
        }

        private void AddBuffer()
        {
            var position = unitTransform.position.ToVector3();
            var time = unit.world.time.ToFloat();

            positionInterpolator.AddBuffer(position, time);
            Log.Error("Add BufferItem:{0}, {1}", position, time);
            
            var rotation = Quaternion.LookRotation(unitTransform.direction.ToVector3(), Vector3.up);
            rotationInterpolator.AddBuffer(rotation, time);
        }

        public override void OnUpdate()
        {
            var deltaTime = Time.deltaTime;
            AdjustServerTime(deltaTime);
            
            var lerpTime = serverTime - interpolationBackTime;
            positionInterpolator.Update(deltaTime, lerpTime, serverTime);
            rotationInterpolator.Update(deltaTime, lerpTime, serverTime);

            var oldPosition = cachedTransform.position;
            
            var targetPosition = positionInterpolator.GetInterpolatedValue();
            var targetRotation = rotationInterpolator.GetInterpolatedValue();
            SetPositionAndRotation(targetPosition, targetRotation);

            var speed = Vector3.Distance(oldPosition, targetPosition) / deltaTime;
            Debug.LogWarningFormat("Speed:{0}", speed);
        }
        
        private void AdjustServerTime(float deltaTime)
        {
            serverTimeSec += deltaTime;
            var dif = desiredServerTimeOffset - currentServerTimeOffset;
            Log.Error("{0}:{1}", nameof(AdjustServerTime), dif);
            var difAbs = Mathf.Abs(dif);
            if (difAbs > 0)
            {
                if (difAbs > 0.2f)
                {
                    serverTimeSec += desiredServerTimeOffset;
                    currentServerTimeOffset = 0;
                    desiredServerTimeOffset = 0;
                    
                    Log.Error("{0}:{1}", nameof(AdjustServerTime), dif);
                }
                else
                {
                    var deltaDif = deltaTime * Mathf.Sign(dif) * 0.01f;
                    if (Mathf.Abs(deltaDif) >= difAbs)
                    {
                        currentServerTimeOffset = desiredServerTimeOffset;
                    }
                    else
                    {
                        currentServerTimeOffset += deltaDif;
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