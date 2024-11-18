// using System;
// using System.Collections.Generic;
// using Framework.Core;
// using Framework.Logger;
// using UnityEngine;
//
// namespace Examples
// {
//     public class UnitViewProxyMover : UnitViewMover
//     {
//         [SerializeField]
//         private bool debug;
//
//         private List<MoveInfo> queue;
//
//         private float lerpTime = 0;
//         private float lastMoveTime = 0;
//
//         public override void OnStart()
//         {
//             base.OnStart();
//             
//             queue = new List<MoveInfo>(1f / unit.world.deltaTime + 1);
//             
//             var info = new MoveInfo();
//             info.posStart = unit.transform.position.ToVector3();
//             info.posEnd = info.posStart;
//             info.rotStart = Quaternion.identity;
//             info.rotEnd = info.rotStart;
//             info.deltaTime = 0;
//             queue.Add(info);
//             AddMoveInfo(info);
//
//             lerpTime = 0;
//             lastMoveTime = Time.time;
//         }
//
//         public override void OnUnitMove()
//         {
//             var nowTime = Time.time;
//             var deltaTime = nowTime - lastMoveTime;
//             lastMoveTime = nowTime;
//             
//             var info = new MoveInfo();
//             if (queue.Count > 0)
//             {
//                 var last = queue[queue.Count - 1];
//                 info.posStart = last.posEnd;
//                 info.rotStart = last.rotEnd;
//             }
//             else
//             {
//                 info.posStart = cachedTransform.position;
//                 info.rotStart = cachedTransform.rotation;
//             }
//
//             info.posEnd = unit.transform.position.ToVector3();
//             var dir = info.posEnd - info.posStart;
//             if (Vector3.SqrMagnitude(dir) > 0)
//             {
//                 info.rotEnd = Quaternion.LookRotation(info.posEnd - info.posStart, Vector3.up);
//             }
//             else
//             {
//                 info.rotEnd = info.rotStart;
//             }
//
//             info.deltaTime = deltaTime;
//             queue.Add(info);
//             Debug.LogError(1 + "   " + info);
//         }
//
//         private void AddMoveInfo(in MoveInfo info)
//         {
//             
//         }
//
//         public override void OnUpdate()
//         {
//             if (queue.Count <= 0)
//             {
//                 Log.Warning("0");
//                 return;
//             }
//
//             lerpTime += Time.deltaTime;
//
//             var position = cachedTransform.position;
//             var rotation = cachedTransform.rotation;
//             while (queue.Count > 0)
//             {
//                 var info = queue[0];
//                 if (info.deltaTime <= 0)
//                 {
//                     position = info.posEnd;
//                     rotation = info.rotEnd;
//                     queue.RemoveAt(0);
//                 }
//                 else
//                 {
//                     var percent = lerpTime / info.deltaTime;
//                     position = Vector3.Lerp(info.posStart, info.posEnd, percent);
//                     rotation = Quaternion.Lerp(info.rotStart, info.rotEnd, percent);
//                     
//                     if (lerpTime >= info.deltaTime)
//                     {
//                         lerpTime -= info.deltaTime;
//                         queue.RemoveAt(0);
//                     }
//                     else
//                     {
//                         break;
//                     }
//                 }
//             }
//
//             cachedTransform.SetPositionAndRotation(position, rotation);
//         }
//
// #if UNITY_EDITOR
//         private void OnDrawGizmosSelected()
//         {
//             if (debug && queue.Count > 0)
//             {
//                 var info = queue[0];
//                 if (info.posStart != info.posEnd)
//                 {
//                     Gizmos.color = Color.red;
//                     Gizmos.DrawWireSphere(info.posStart, 1);
//                 
//                     Gizmos.color = Color.green;
//                     Gizmos.DrawWireSphere(info.posEnd, 1);
//                 }
//             }
//         }
// #endif
//     }
//
//     public struct MoveInfo
//     {
//         public Vector3 posStart;
//         public Vector3 posEnd;
//         public Quaternion rotStart;
//         public Quaternion rotEnd;
//         public float deltaTime;
//
//         public override string ToString()
//         {
//             return StringUtility.Format("posStart:{0}   posEnd:{1}   deltaTime:{2}", posStart, posEnd, deltaTime);
//         }
//     }
// }


// using System.Collections.Generic;
// using Framework.Core;
// using Framework.Logger;
// using UnityEngine;
//
// namespace Examples
// {
//     //SmoothSync
//     public class UnitViewProxyMover : UnitViewMover
//     {
//         private int bufferCount;
//         private List<MoveInfo> queue;
//
//         [SerializeField, Min(0)]
//         private float interpolationBackTime = 0.1f;
//         private float localTime;
//         private float serverTime;
//         private float lastServerTimeWasSet;
//         
//         public float approximateServerTime
//         {
//             get
//             {
//                 return serverTime + (localTime - lastServerTimeWasSet);
//             }
//             set
//             {
//                 serverTime = value;
//                 lastServerTimeWasSet = localTime;
//             }
//         }
//
//         public override void OnStart()
//         {
//             base.OnStart();
//             localTime = 0;
//             
//             bufferCount = (1f / unit.world.deltaTime + 1) * (1 + interpolationBackTime) + 1;
//             queue = new List<MoveInfo>(bufferCount);
//
//             var info = RequireMoveInfo();
//             info.position = unit.transform.position.ToVector3();
//             info.rotation = Quaternion.identity;
//             info.time = unit.world.time;
//             info.receivedTime = localTime;
//             AddMoveInfo(info);
//         }
//
//         public override void OnUnitMove()
//         {
//             var info = RequireMoveInfo();
//             info.position = unit.transform.position.ToVector3();
//             info.time = unit.world.time;
//             info.receivedTime = localTime;
//
//             var last = queue[0];
//             var dir = info.position - last.position;
//             if (Vector3.SqrMagnitude(dir) > 0)
//             {
//                 info.rotation = Quaternion.LookRotation(dir, Vector3.up);
//             }
//             else
//             {
//                 info.rotation = last.rotation;
//             }
//
//             AddMoveInfo(info);
//             Log.Error("AddMoveInfo: {0}", info);
//         }
//
//         public void OnUnitTeleport()
//         {
//             var info = RequireMoveInfo();
//             info.position = unit.transform.position.ToVector3();
//             info.time = unit.world.time;
//             info.receivedTime = localTime;
//             info.teleport = true;
//
//             var last = queue[0];
//             var dir = info.position - last.position;
//             if (Vector3.SqrMagnitude(dir) > 0)
//             {
//                 info.rotation = Quaternion.LookRotation(dir, Vector3.up);
//             }
//             else
//             {
//                 info.rotation = last.rotation;
//             }
//
//             AddMoveInfo(info);
//             Log.Error("AddMoveInfo: {0}", info);
//         }
//         
//         private MoveInfo RequireMoveInfo()
//         {
//             MoveInfo info;
//             if (queue.Count >= bufferCount)
//             {
//                 var lastIndex = queue.Count - 1;
//                 info = queue[lastIndex];
//                 info.Clear();
//                 
//                 queue.RemoveAt(lastIndex);
//             }
//             else
//             {
//                 info = new MoveInfo();
//             }
//
//             return info;
//         }
//
//         private void AddMoveInfo(MoveInfo info)
//         {
//             if (queue.Count >= bufferCount)
//             {
//                 queue.RemoveAt(queue.Count - 1);
//             }
//
//             queue.Insert(0, info);
//         }
//
//         public override void OnUpdate()
//         {
//             if (!isStart)
//             {
//                 return;
//             }
//
//             localTime += Time.deltaTime;
//             AdjustServerTime();
//             
//             var count = queue.Count;
//             if (count == 0)
//             {
//                 return;
//             }
//
//             var info = queue[0];
//             var lerpTime = approximateServerTime - interpolationBackTime;
//
//             var position = cachedTransform.position;
//             var rotation = cachedTransform.rotation;
//             if (count == 1)
//             {
//                 position = info.position;
//                 rotation = info.rotation;
//             }
//             else if (info.time > lerpTime)
//             {
//                 Interpolate(lerpTime, out position, out rotation);
//             }
//             else
//             {
//                 Extrapolate();
//             }
//
//             var oldPosition = cachedTransform.position;
//             Log.Error("Speed: " + Vector3.Distance(oldPosition, position) / Time.deltaTime);
//             
//             cachedTransform.SetPositionAndRotation(position, rotation);
//         }
//
//         private void AdjustServerTime()
//         {
//             if (queue.Count == 0)
//             {
//                 return;
//             }
//
//             var info = queue[0];
//             var time = info.time + (localTime - info.receivedTime);
//
//             var timeChangeMagnitude = Mathf.Abs(approximateServerTime - time);
//             var timeCorrection = Mathf.Max(0.1f * Time.deltaTime, 0.000244f);
//             Log.Error("timeChangeMagnitude: {0}   timeCorrection: {1}", timeChangeMagnitude, timeCorrection);
//             if (queue.Count < bufferCount || timeChangeMagnitude >= 3 || timeChangeMagnitude <= timeCorrection)
//             {
//                 approximateServerTime = time;
//             }
//             else if (approximateServerTime < time)
//             {
//                 approximateServerTime += timeCorrection;
//             }
//             else
//             {
//                 approximateServerTime -= timeCorrection;
//             }
//         }
//
//         private void Interpolate(float lerpTime, out Vector3 position, out Quaternion rotation)
//         {
//             Log.Error("Interpolate: lerpTime: {0}", lerpTime);
//             var count = queue.Count;
//             var stateIndex = 0;
//             for (; stateIndex < count; stateIndex++)
//             {
//                 if (queue[stateIndex].time <= lerpTime)
//                 {
//                     break;
//                 }
//             }
//
//             if (stateIndex == count)
//             {
//                 Log.Error("Interpolate out of range");
//                 stateIndex -= 1;
//             }
//
//             var end = queue[stateIndex - 1];
//             var start = queue[stateIndex];
//             var t = (lerpTime - start.time) / (end.time - start.time);
//             position = Vector3.Lerp(start.position, end.position, t);
//             rotation = Quaternion.Lerp(start.rotation, end.rotation, t);
//         }
//         
//         private void Extrapolate()
//         {
//             Log.Error("Extrapolate");
//         }
//     }
//
//     public class MoveInfo
//     {
//         public Vector3 position;
//         public Quaternion rotation;
//         public bool teleport;
//         public float time;
//         public float receivedTime;
//
//         public void Clear()
//         {
//             position = Vector3.zero;
//             rotation = Quaternion.identity;
//             teleport = false;
//             time = 0;
//             receivedTime = 0;
//         }
//
//         public override string ToString()
//         {
//             return StringUtility.Format("position:{0}   rotation:{1}   time:{2}   receivedTime:{3}", position, rotation, time, receivedTime);
//         }
//     }
// }


// using System.Collections.Generic;
// using System.Text;
// using Framework.Core;
// using Framework.Logger;
// using UnityEngine;
//
// namespace Examples
// {
//     //SmoothSync
//     public class UnitViewProxyMover : UnitViewMover
//     {
//         private int bufferCount;
//         private List<MoveInfo> buffers;
//         private bool isTeleportedThisTick;
//         
//         [SerializeField, Min(0)]
//         private float interpolationBackTime = 0.1f;
//         private float localTime;
//         private float serverTime;
//         private float lastServerTimeWasSet;
//
//         public float approximateServerTime
//         {
//             get
//             {
//                 return serverTime + (localTime - lastServerTimeWasSet);
//             }
//             set
//             {
//                 serverTime = value;
//                 lastServerTimeWasSet = localTime;
//             }
//         }
//
//         private readonly StringBuilder stringBuilder = new StringBuilder();
//
//         public override void OnCreate(Unit u)
//         {
//             base.OnCreate(u);
//             localTime = 0;
//             
//             bufferCount = Mathf.Max(30, (1f / unit.world.deltaTime + 1) * (1 + interpolationBackTime) * 2 + 1);
//             //Log.Error("bufferCount:{0}", bufferCount);
//             buffers = new List<MoveInfo>(bufferCount);
//             
//             AddMoveInfo();
//             
//             cachedTransform.SetPositionAndRotation(unitTransform.position.ToVector3(), Quaternion.LookRotation(unitTransform.direction.ToVector3(), Vector3.up));
//             unitTransform.onPositionTeleport += OnUnitPositionTeleport;
//         }
//
//         private void OnUnitPositionTeleport()
//         {
//             isTeleportedThisTick = true;
//         }
//
//         public override void OnUnitMove()
//         {
//             AddMoveInfo();
//             isTeleportedThisTick = false;
//         }
//
//         private void AddMoveInfo()
//         {
//             var info = RequireMoveInfo();
//
//             info.position = unitTransform.position.ToVector3();
//             info.rotation = Quaternion.LookRotation(unitTransform.direction.ToVector3(), Vector3.up);
//             info.teleport = isTeleportedThisTick;
//             info.time = unit.world.time;
//             info.receivedTime = localTime;
//             
//             buffers.Insert(0, info);
//             Log.Error("AddMoveInfo: {0}", info);
//         }
//
//         private MoveInfo RequireMoveInfo()
//         {
//             MoveInfo info;
//             if (buffers.Count >= bufferCount)
//             {
//                 var lastIndex = buffers.Count - 1;
//                 info = buffers[lastIndex];
//                 info.Clear();
//                 
//                 buffers.RemoveAt(lastIndex);
//             }
//             else
//             {
//                 info = new MoveInfo();
//             }
//
//             return info;
//         }
//
//         public override void OnUpdate()
//         {
//             localTime += Time.deltaTime;
//
//             var count = buffers.Count;
//             if (count == 0)
//             {
//                 return;
//             }
//             
//             stringBuilder.Clear();
//             stringBuilder.AppendFormat("localTime:{0}", localTime);
//
//             AdjustServerTime();
//             
//             var info = buffers[0];
//             var lerpTime = approximateServerTime - interpolationBackTime;
//
//             Vector3 position;
//             Quaternion rotation;
//             if (count == 1)
//             {
//                 stringBuilder.AppendFormat("\nCount == 1");
//                 position = info.position;
//                 rotation = info.rotation;
//             }
//             else if (info.time > lerpTime)
//             {
//                 Interpolate(lerpTime, out position, out rotation);
//             }
//             else
//             {
//                 Extrapolate(out position, out rotation);
//             }
//
//             var oldPosition = cachedTransform.position;
//             cachedTransform.SetPositionAndRotation(position, rotation);
//
//             stringBuilder.AppendFormat("\nPosition:{0}, Rotation:{1}, Speed:{2}", position, rotation.eulerAngles, Vector3.Distance(oldPosition, position) / Time.deltaTime);
//             Log.Error(stringBuilder.ToString());
//         }
//
//         private void AdjustServerTime()
//         {
//             stringBuilder.Append("\nAdjustServerTime");
//             var info = buffers[0];
//             var time = info.time + (localTime - info.receivedTime);
//
//             var timeChangeMagnitude = Mathf.Abs(approximateServerTime - time);
//             var timeCorrection = Mathf.Max(0.1f * Time.deltaTime, 0.000244f);
//
//             string color;
//             if (buffers.Count < bufferCount || timeChangeMagnitude >= 3 || timeChangeMagnitude <= timeCorrection)
//             {
//                 approximateServerTime = time;
//                 color = "00FF00";
//             }
//             else if (approximateServerTime < time)
//             {
//                 var scale = timeChangeMagnitude / 3;
//                 var multi = timeChangeMagnitude / timeCorrection;
//                 stringBuilder.AppendFormat(", correction:{0}", timeCorrection * (scale * (multi - 1) + 1));
//                 approximateServerTime += timeCorrection * (scale * (multi - 1) + 1);
//                 color = "0000FF";
//             }
//             else
//             {
//                 approximateServerTime -= timeCorrection;
//                 color = "FF0000";
//             }
//             
//             stringBuilder.AppendFormat(", <color=#{0}>timeChangeMagnitude:{1}, timeCorrection:{2}, time:{3}, approximateServerTime:{4}</color>", color, timeChangeMagnitude, timeCorrection, time, approximateServerTime);
//         }
//
//         private void Interpolate(float lerpTime, out Vector3 position, out Quaternion rotation)
//         {
//             stringBuilder.AppendFormat("\nInterpolate: lerpTime:{0}", lerpTime);
//             var count = buffers.Count;
//             var stateIndex = 0;
//             for (; stateIndex < count; stateIndex++)
//             {
//                 if (buffers[stateIndex].time <= lerpTime)
//                 {
//                     break;
//                 }
//             }
//             
//             if (stateIndex == count)
//             {
//                 //Log.Error("Interpolate out of range");
//                 stateIndex -= 1;
//             }
//
//             var end = buffers[stateIndex - 1];
//             var start = buffers[stateIndex];
//             
//             stringBuilder.AppendFormat(", teleport:{0}", end.teleport);
//
//             if (end.teleport)
//             {
//                 position = end.position;
//                 rotation = end.rotation;
//             }
//             else
//             {
//                 var t = (lerpTime - start.time) / (end.time - start.time);
//                 position = Vector3.Lerp(start.position, end.position, t);
//                 rotation = Quaternion.Lerp(start.rotation, end.rotation, t);
//             }
//         }
//         
//         private void Extrapolate(out Vector3 position, out Quaternion rotation)
//         {
//             stringBuilder.AppendFormat("\nExtrapolate: ");
//             
//             var start = buffers[1];
//             var end = buffers[0];
//             var velocity = (end.position - start.position) / (end.time - start.time);
//             position = end.position + velocity * Time.deltaTime;
//             rotation = end.rotation;
//             
//             stringBuilder.AppendFormat("velocity:{0}", velocity);
//         }
//     }
//
//     public abstract class MoveInfoBase
//     {
//         public Vector3 position;
//         public Quaternion rotation;
//         public bool teleport;
//
//         public virtual void Clear()
//         {
//             position = Vector3.zero;
//             rotation = Quaternion.identity;
//             teleport = false;
//         }
//     }
//     
//     public class MoveInfo : MoveInfoBase
//     {
//         public float time;
//         public float receivedTime;
//
//         public override void Clear()
//         {
//             time = 0;
//             receivedTime = 0;
//             base.Clear();
//         }
//
//         public override string ToString()
//         {
//             return StringUtility.Format("position:{0}, rotation:{1}, teleport:{2}, time:{3}, receivedTime:{4}", position, rotation, teleport, time, receivedTime);
//         }
//     }
// }