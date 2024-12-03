using System.Text;
using Framework.Core;
using UnityEngine;

namespace Examples
{
    //SmoothSync
    public class UnitViewProxyMover : UnitViewMover
    {
        private int bufferCount;
        //private List<MoveInfo> buffers;
        private CircleList<MoveInfo> buffers;
        private bool isTeleportedPositionThisTick;
        private bool isTeleportedRotationThisTick;
        private Vector3 position;
        private Quaternion rotation;
        
        [SerializeField, Min(0)]
        private float interpolationBackTime = 0.1f;
        private float localTime;
        private bool isInCorrection;
        //private bool isInExtrapolate;
        
        private float serverTime;
        private float lastServerTimeWasSet;

        public float approximateServerTime
        {
            get
            {
                return serverTime + (localTime - lastServerTimeWasSet);
            }
            set
            {
                serverTime = value;
                lastServerTimeWasSet = localTime;
            }
        }

        private Rigidbody cachedRigidbody;
        private readonly Vector3 offset = new Vector3(5, 0, 0);
        private readonly StringBuilder stringBuilder = new StringBuilder();

        protected override void Awake()
        {
            base.Awake();
            position = cachedTransform.position;
            rotation = cachedTransform.rotation;
        }

        public override void OnCreate(Unit u)
        {
            base.OnCreate(u);
            localTime = 0;
            
            bufferCount = Mathf.Max(15, (1f / unit.world.deltaTime + 1) * (1 + interpolationBackTime) + 1);
            buffers = new CircleList<MoveInfo>(bufferCount);
            
            var moveInfo = AddMoveInfo();
            
            SetPositionAndRotation(moveInfo.position, moveInfo.rotation);
            unitTransform.onPositionTeleport += OnUnitPositionTeleport;
            unitTransform.onRotationTeleport += OnUniRotationTeleport;
            
            cachedRigidbody = FindObjectOfType<Rigidbody>();
            cachedRigidbody.position = moveInfo.position + offset;
            cachedRigidbody.rotation = moveInfo.rotation;
            cachedRigidbody.transform.SetPositionAndRotation(moveInfo.position + offset, moveInfo.rotation);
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
            var moveInfo = AddMoveInfo();
            isTeleportedPositionThisTick = false;
            isTeleportedRotationThisTick = false;
            
            cachedRigidbody.MovePosition(moveInfo.position + offset);
            cachedRigidbody.MoveRotation(moveInfo.rotation);
        }

        private MoveInfo AddMoveInfo()
        {
            var info = RequireMoveInfo();

            info.position = unitTransform.position.ToVector3();
            info.rotation = Quaternion.LookRotation(unitTransform.direction.ToVector3(), Vector3.up);
            info.teleportPosition = isTeleportedPositionThisTick;
            info.teleportRotation = isTeleportedRotationThisTick;
            info.time = unit.world.time;
            
            info.receivedTime = localTime;
            
            buffers.AddLast(info);
            
            var data = new MoverMoveData();
            data.frame = unit.world.frame;
            data.position = info.position;
            data.rotation = info.rotation;

            GameObject go = null;
            //var go = MoverMoveManager.Instance.AddTickData(unit.id, data);
            var str = StringUtility.Format("AddMoveInfo: {0}, {1}", unit.world.frame, info);
            Debug.LogWarning(str, go);

            return info;
        }

        private MoveInfo RequireMoveInfo()
        {
            MoveInfo info;
            var count = buffers.Count;
            if (count >= bufferCount)
            {
                info = buffers[0];
                info.Clear();
                
                buffers.RemoveFirst();
            }
            else
            {
                info = new MoveInfo();
            }

            return info;
        }

        public override void OnUpdate()
        {
            var deltaTime = Time.deltaTime;
            localTime += deltaTime;
            
            var count = buffers.Count;
            if (count == 0)
            {
                return;
            }
            
            stringBuilder.Clear();
            stringBuilder.AppendFormat("localTime:{0}, deltaTime:{1}", localTime, deltaTime);
            
            var endIndex = count - 1;
            AdjustServerTime(endIndex);
            
            var lerpTime = approximateServerTime - interpolationBackTime;
            var latestInfo = buffers[endIndex];

            Vector3 targetPosition;
            Quaternion targetRotation;
            if (count == 1)
            {
                targetPosition = latestInfo.position;
                targetRotation = latestInfo.rotation;
                
                stringBuilder.AppendFormat("\nCount == 1");
            }
            else if (latestInfo.time > lerpTime)
            {
                var index = 0;
                for (; index < endIndex; index++)
                {
                    if (lerpTime >= buffers[index].time && lerpTime < buffers[index + 1].time)
                    {
                        break;
                    }
                }

                if (index == endIndex)
                {
                    //Log.Error("Interpolate out of range");
                    index = endIndex - 1;
                }
                
                var end = buffers[index + 1];
                if (end.teleportPosition)
                {
                    targetPosition = end.position;
                    stringBuilder.AppendFormat("\nInterpolate position: teleport:{0}, start:{1}, end:{2}", lerpTime, end.position, end.position);
                }
                else
                {
                    var start = buffers[index];
                    var t = (lerpTime - start.time) / (end.time - start.time);
                    targetPosition = Vector3.Lerp(start.position, end.position, t);

                    stringBuilder.AppendFormat("\nInterpolate position: lerpTime:{0}, start:{1}, end:{2}, t:{3}, index:{4}", lerpTime, start, end, t, index);
                }

                if (end.teleportRotation)
                {
                    targetRotation = end.rotation;
                    //stringBuilder.AppendFormat("\nInterpolate rotation: teleport:{0}, start:{1}, end:{2}", lerpTime, end.rotation, end.rotation);
                }
                else
                {
                    var start = buffers[index];
                    var t = (lerpTime - start.time) / (end.time - start.time);
                    targetRotation = Quaternion.Lerp(start.rotation, end.rotation, t);

                    //stringBuilder.AppendFormat("\nInterpolate rotation: lerpTime:{0}, start:{1}, end:{2}, t:{3}, index:{4}", lerpTime, start, end, t, index);
                }
            }
            else
            {
                //isInExtrapolate = true;
                var start = buffers[endIndex - 1];
                var end = buffers[endIndex];
                var velocity = (end.position - start.position) / (end.time - start.time);
                targetPosition = position + velocity * deltaTime;
                targetRotation = end.rotation;
            
                stringBuilder.AppendFormat("\n<color=#FF0000>Extrapolate</color>: velocity:{0}, endIndex:{1}", velocity, endIndex);
            }

            var oldPosition = position;
            SetPositionAndRotation(targetPosition, targetRotation);

            var speed = Vector3.Distance(oldPosition, targetPosition) / deltaTime;
            stringBuilder.AppendFormat("\nPosition:{0:F6}, Speed:{1}", targetPosition, speed);
            
            var data = new MoverMoveData();
            data.frame = unit.world.frame;
            data.position = targetPosition;
            data.rotation = targetRotation;
            data.deltaTime = deltaTime;
            data.speed = speed;
            GameObject go = null;
            //go = MoverMoveManager.Instance.AddData(unit.id, data);

            stringBuilder.AppendLine();
            for (var i = buffers.Count - 1; i >= 0; i--)
            {
                var buffer = buffers[i];
                stringBuilder.AppendFormat("\n{0}:{1}, frame:{2}", i, buffer, (int) (buffer.time / unit.world.deltaTime));
            }

            var s = stringBuilder.ToString();
            if (speed > 0.1f && (speed > 5.1f || speed < 4.9f))
            {
                Debug.LogError(s, go);
            }
            else
            {
                Debug.LogWarning(s, go);
            }
        }
        
        private void AdjustServerTime(int index)
        {
            stringBuilder.Append("\nAdjustServerTime");
            var info = buffers[index];
            var time = info.time + (localTime - info.receivedTime);
            
            var timeChangeMagnitude = Mathf.Abs(approximateServerTime - time);
            var timeCorrection = Mathf.Max(0.1f * Time.deltaTime, 0.000244f);
            
            var color = "FFFFFF";
            if (buffers.Count < 3 || timeChangeMagnitude >= 3 || isInCorrection && timeChangeMagnitude <= timeCorrection)
            {
                approximateServerTime = time;
                isInCorrection = false;
                color = "00FF00";
            }
            else if (isInCorrection || timeChangeMagnitude > interpolationBackTime * 0.5f)
            {
                isInCorrection = true;
                var scale = timeChangeMagnitude / (interpolationBackTime * 0.5f);
                var multi = timeChangeMagnitude / timeCorrection;
                var correction = timeCorrection * (scale * (multi - 1) + 1);
                stringBuilder.AppendFormat(", correction:{0}", correction);
                
                if (approximateServerTime < time)
                {
                    approximateServerTime += correction;
                    color = "0000FF";
                }
                else
                {
                    approximateServerTime -= correction;
                    color = "FF0000";
                }
            }
             
            stringBuilder.AppendFormat(", <color=#{0}>timeChangeMagnitude:{1}, timeCorrection:{2}, time:{3}, approximateServerTime:{4}</color>", color, timeChangeMagnitude, timeCorrection, time, approximateServerTime);
        }

        private void SetPositionAndRotation(Vector3 newPosition, Quaternion newRotation)
        {
            position = newPosition;
            rotation = newRotation;
            cachedTransform.SetPositionAndRotation(position, rotation);
        }
    }

    public abstract class MoveInfoBase
    {
        public Vector3 position;
        public Quaternion rotation;
        public bool teleportPosition;
        public bool teleportRotation;

        public virtual void Clear()
        {
            position = Vector3.zero;
            rotation = Quaternion.identity;
            teleportPosition = false;
            teleportRotation = false;
        }
    }
    
    public class MoveInfo : MoveInfoBase
    {
        public float time;
        public float receivedTime;

        public override void Clear()
        {
            time = 0;
            receivedTime = 0;
            base.Clear();
        }

        public override string ToString()
        {
            return string.Format("position:{0:F6}, time:{1}, receivedTime:{2}", position, time, receivedTime);
        }
    }
}