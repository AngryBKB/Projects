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

        public override void OnStart()
        {
            base.OnStart();
            localTime = 0;
            
            bufferCount = (1f / unit.world.deltaTime + 1) * (1 + interpolationBackTime) + 1;
            Log.Error("bufferCount:{0}", bufferCount);
            buffers = new List<MoveInfo>(bufferCount);
            
            CreateMoveInfo();
        }

        public override void OnUnitMove()
        {
            CreateMoveInfo();
        }

        public void OnUnitTeleport()
        {
            CreateMoveInfo(true);
        }

        private void CreateMoveInfo(bool teleport = false)
        {
            var info = RequireMoveInfo();

            info.position = unitTransform.position.ToVector3();
            info.rotation = Quaternion.LookRotation(unitTransform.direction.ToVector3(), Vector3.up);
            info.time = unit.world.time;
            info.receivedTime = localTime;
            info.teleport = teleport;
            
            AddMoveInfo(info);
        }

        private void AddMoveInfo(MoveInfo info)
        {
            if (buffers.Count >= bufferCount)
            {
                buffers.RemoveAt(buffers.Count - 1);
            }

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
            if (!isStart)
            {
                return;
            }
            
            localTime += Time.deltaTime;

            var count = buffers.Count;
            if (count == 0)
            {
                return;
            }
            
            stringBuilder.Clear();

            AdjustServerTime();
            
            var info = buffers[0];
            var lerpTime = approximateServerTime - interpolationBackTime;

            Vector3 position;
            Quaternion rotation;
            if (count == 1)
            {
                position = info.position;
                rotation = info.rotation;
                stringBuilder.AppendFormat("\nCount == 1");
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

            stringBuilder.AppendFormat("\nPosition:{0}, Rotation:{1}, Speed: {2}", position, rotation, Vector3.Distance(oldPosition, position) / Time.deltaTime);
            Log.Error(stringBuilder.ToString());
        }

        private void AdjustServerTime()
        {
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
                approximateServerTime += timeCorrection;
                color = "0000FF";
            }
            else
            {
                approximateServerTime -= timeCorrection;
                color = "FF0000";
            }
            
            stringBuilder.AppendFormat("AdjustServerTime: <color=#{0}>timeChangeMagnitude:{1}, timeCorrection:{2}, time:{3}, approximateServerTime:{4}</color>", color, timeChangeMagnitude, timeCorrection, time, approximateServerTime);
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

    public class MoveInfo
    {
        public Vector3 position;
        public Quaternion rotation;
        public bool teleport;
        public float time;
        public float receivedTime;

        public void Clear()
        {
            position = Vector3.zero;
            rotation = Quaternion.identity;
            teleport = false;
            time = 0;
            receivedTime = 0;
        }

        public override string ToString()
        {
            return StringUtility.Format("position:{0}, rotation:{1}, time:{2}, receivedTime:{3}", position, rotation, time, receivedTime);
        }
    }
}