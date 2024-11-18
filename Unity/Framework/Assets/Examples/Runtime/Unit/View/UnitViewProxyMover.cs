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
        private List<MoveInfo> buffers;
        private readonly List<MoveInfo> unusedBuffers = new List<MoveInfo>(8);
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
            
            var bufferCount = Mathf.Max(30, (1f / unit.world.deltaTime + 1) * interpolationBackTime * 2 + 1);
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
            
            buffers.Add(info);
            Log.Error("AddMoveInfo: {0}", info);
        }

        private MoveInfo RequireMoveInfo()
        {
            MoveInfo info;
            var count = unusedBuffers.Count;
            if (count > 0)
            {
                var lastIndex = count - 1;
                info = unusedBuffers[lastIndex];
                info.Clear();
                
                unusedBuffers.RemoveAt(lastIndex);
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
            var lerpTime = approximateServerTime - interpolationBackTime;
            
            var index = -1;
            var endIndex = count - 1;
            for (var i = 0; i < endIndex; i++)
            {
                if (lerpTime >= buffers[i].time && lerpTime < buffers[i + 1].time)
                {
                    index = i;
                    break;
                }
            }

            if (index < 0)
            {
                Log.Error(stringBuilder.ToString());
                return;
            }

            Vector3 position;
            Quaternion rotation;
            if (index < endIndex)
            {
                var end = buffers[index + 1];
                if (end.teleport)
                {
                    position = end.position;
                    rotation = end.rotation;
                }
                else
                {
                    var start = buffers[index];
                    var t = (lerpTime - start.time) / (end.time - start.time);
                    position = Vector3.Lerp(start.position, end.position, t);
                    rotation = Quaternion.Lerp(start.rotation, end.rotation, t);

                    stringBuilder.AppendFormat("\nInterpolate: lerpTime:{0}, start:{1}, end:{2}, t:{3}", lerpTime, start.position, end.position, t);
                }
            }
            else if (index > 0)
            {
                var start = buffers[index - 1];
                var end = buffers[index];
                var velocity = (end.position - start.position) / (end.time - start.time);
                position = end.position + velocity * Time.deltaTime;
                rotation = end.rotation;
            
                stringBuilder.AppendFormat("\nExtrapolate: velocity:{0}", velocity);
            }
            else
            {
                var info = buffers[0];
                position = info.position;
                rotation = info.rotation;
                
                stringBuilder.AppendFormat("\nCount == 1");
            }

            var removeIndex = index - 1;
            if (removeIndex > 0)
            {
                for (var i = 0; i < removeIndex; i++)
                {
                    unusedBuffers.Add(buffers[i]);
                }

                buffers.RemoveRange(0, removeIndex);
            }
            
            var oldPosition = cachedTransform.position;
            cachedTransform.SetPositionAndRotation(position, rotation);

            stringBuilder.AppendFormat("\nPosition:{0}, Rotation:{1}, Speed:{2}", position, rotation.eulerAngles, Vector3.Distance(oldPosition, position) / Time.deltaTime);
            Log.Error(stringBuilder.ToString());
        }
        
        private void AdjustServerTime()
        {
            stringBuilder.Append("\nAdjustServerTime");
            var info = buffers[buffers.Count - 1];
            var time = info.time + (localTime - info.receivedTime);
            
            var timeChangeMagnitude = Mathf.Abs(approximateServerTime - time);
            var timeCorrection = Mathf.Max(0.1f * Time.deltaTime, 0.000244f);
            
            var color = "FFFFFF";
            if (buffers.Count <= 2 || timeChangeMagnitude >= 3)
            {
                approximateServerTime = time;
                color = "00FF00";
            }
            else if (timeChangeMagnitude > interpolationBackTime * 0.5f)
            {
                var scale = timeChangeMagnitude / 3;
                var multi = timeChangeMagnitude / timeCorrection;
                var correction = time * (scale * (multi - 1) + 1);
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
             
            stringBuilder.AppendFormat(", <color=#{0}>timeChangeMagnitude:{1}, timeCorrection:{2}, time:{3}, approximateServerTime:{4}, buffCount:{5}</color>", color, timeChangeMagnitude, timeCorrection, time, approximateServerTime, buffers.Count);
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