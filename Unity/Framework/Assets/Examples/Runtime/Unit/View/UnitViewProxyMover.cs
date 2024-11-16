using System.Collections.Generic;
using System.Text;
using Framework.Core;
using Framework.Logger;
using UnityEngine;

namespace Examples
{
    //SmoothSync
    public class UnitViewProxyMover : UnitViewMover
    {
        private int bufferCount;
        private List<MoveInfo> buffers;
        private bool isTeleportedThisTick;
        
        [SerializeField, Min(0)]
        private float interpolationBackTime = 0.1f;
        private float localTime;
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

        private readonly StringBuilder stringBuilder = new StringBuilder();

        public override void OnCreate(Unit u)
        {
            base.OnCreate(u);
            localTime = 0;
            
            bufferCount = Mathf.Max(30, (1f / unit.world.deltaTime + 1) * (1 + interpolationBackTime) * 2 + 1);
            //Log.Error("bufferCount:{0}", bufferCount);
            buffers = new List<MoveInfo>(bufferCount);
            
            AddMoveInfo();
            
            cachedTransform.SetPositionAndRotation(unitTransform.position.ToVector3(), Quaternion.LookRotation(unitTransform.direction.ToVector3(), Vector3.up));
            unitTransform.onPositionTeleport += OnUnitPositionTeleport;
        }

        private void OnUnitPositionTeleport()
        {
            isTeleportedThisTick = true;
        }

        public override void OnUnitMove()
        {
            AddMoveInfo();
            isTeleportedThisTick = false;
        }

        private void AddMoveInfo()
        {
            var info = RequireMoveInfo();

            info.position = unitTransform.position.ToVector3();
            info.rotation = Quaternion.LookRotation(unitTransform.direction.ToVector3(), Vector3.up);
            info.teleport = isTeleportedThisTick;
            info.time = unit.world.time;
            info.receivedTime = localTime;
            
            buffers.Insert(0, info);
            Log.Error("AddMoveInfo: {0}", info);
        }

        private MoveInfo RequireMoveInfo()
        {
            MoveInfo info;
            if (buffers.Count >= bufferCount)
            {
                var lastIndex = buffers.Count - 1;
                info = buffers[lastIndex];
                info.Clear();
                
                buffers.RemoveAt(lastIndex);
            }
            else
            {
                info = new MoveInfo();
            }

            return info;
        }

        public override void OnUpdate()
        {
            localTime += Time.deltaTime;

            var count = buffers.Count;
            if (count == 0)
            {
                return;
            }
            
            stringBuilder.Clear();
            stringBuilder.AppendFormat("localTime:{0}", localTime);

            AdjustServerTime();
            
            var info = buffers[0];
            var lerpTime = approximateServerTime - interpolationBackTime;

            Vector3 position;
            Quaternion rotation;
            if (count == 1)
            {
                stringBuilder.AppendFormat("\nCount == 1");
                position = info.position;
                rotation = info.rotation;
            }
            else if (info.time > lerpTime)
            {
                Interpolate(lerpTime, out position, out rotation);
            }
            else
            {
                Extrapolate(out position, out rotation);
            }

            var oldPosition = cachedTransform.position;
            cachedTransform.SetPositionAndRotation(position, rotation);

            stringBuilder.AppendFormat("\nPosition:{0}, Rotation:{1}, Speed:{2}", position, rotation.eulerAngles, Vector3.Distance(oldPosition, position) / Time.deltaTime);
            Log.Error(stringBuilder.ToString());
        }

        private void AdjustServerTime()
        {
            stringBuilder.Append("\nAdjustServerTime");
            var info = buffers[0];
            var time = info.time + (localTime - info.receivedTime);

            var timeChangeMagnitude = Mathf.Abs(approximateServerTime - time);
            var timeCorrection = Mathf.Max(0.1f * Time.deltaTime, 0.000244f);

            string color;
            if (buffers.Count < bufferCount || timeChangeMagnitude >= 3 || timeChangeMagnitude <= timeCorrection)
            {
                approximateServerTime = time;
                color = "00FF00";
            }
            else if (approximateServerTime < time)
            {
                var scale = timeChangeMagnitude / 3;
                var multi = timeChangeMagnitude / timeCorrection;
                stringBuilder.AppendFormat(", correction:{0}", timeCorrection * (scale * (multi - 1) + 1));
                approximateServerTime += timeCorrection * (scale * (multi - 1) + 1);
                color = "0000FF";
            }
            else
            {
                approximateServerTime -= timeCorrection;
                color = "FF0000";
            }
            
            stringBuilder.AppendFormat(", <color=#{0}>timeChangeMagnitude:{1}, timeCorrection:{2}, time:{3}, approximateServerTime:{4}</color>", color, timeChangeMagnitude, timeCorrection, time, approximateServerTime);
        }

        private void Interpolate(float lerpTime, out Vector3 position, out Quaternion rotation)
        {
            stringBuilder.AppendFormat("\nInterpolate: lerpTime:{0}", lerpTime);
            var count = buffers.Count;
            var stateIndex = 0;
            for (; stateIndex < count; stateIndex++)
            {
                if (buffers[stateIndex].time <= lerpTime)
                {
                    break;
                }
            }
            
            if (stateIndex == count)
            {
                //Log.Error("Interpolate out of range");
                stateIndex -= 1;
            }

            var end = buffers[stateIndex - 1];
            var start = buffers[stateIndex];
            
            stringBuilder.AppendFormat(", teleport:{0}", end.teleport);

            if (end.teleport)
            {
                position = end.position;
                rotation = end.rotation;
            }
            else
            {
                var t = (lerpTime - start.time) / (end.time - start.time);
                position = Vector3.Lerp(start.position, end.position, t);
                rotation = Quaternion.Lerp(start.rotation, end.rotation, t);
            }
        }
        
        private void Extrapolate(out Vector3 position, out Quaternion rotation)
        {
            stringBuilder.AppendFormat("\nExtrapolate: ");
            
            var start = buffers[1];
            var end = buffers[0];
            var velocity = (end.position - start.position) / (end.time - start.time);
            position = end.position + velocity * Time.deltaTime;
            rotation = end.rotation;
            
            stringBuilder.AppendFormat("velocity:{0}", velocity);
        }
    }

    public abstract class MoveInfoBase
    {
        public Vector3 position;
        public Quaternion rotation;
        public bool teleport;

        public virtual void Clear()
        {
            position = Vector3.zero;
            rotation = Quaternion.identity;
            teleport = false;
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
            return StringUtility.Format("position:{0}, rotation:{1}, teleport:{2}, time:{3}, receivedTime:{4}", position, rotation, teleport, time, receivedTime);
        }
    }
}