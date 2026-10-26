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

// using System.Text;
// using Framework.Core;
// using UnityEngine;
//
// namespace Examples
// {
//     //SmoothSync
//     public class UnitViewProxyMover : UnitViewMover
//     {
//         private int bufferCount;
//         //private List<MoveInfo> buffers;
//         private CircleList<MoveInfo> buffers;
//         private bool isTeleportedPositionThisTick;
//         private bool isTeleportedRotationThisTick;
//         private Vector3 position;
//         private Quaternion rotation;
//         
//         [SerializeField, Min(0)]
//         private float interpolationBackTime = 0.1f;
//         private float localTime;
//         private bool isInCorrection;
//         //private bool isInExtrapolate;
//         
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
//         private Rigidbody cachedRigidbody;
//         private readonly Vector3 offset = new Vector3(5, 0, 0);
//         private readonly StringBuilder stringBuilder = new StringBuilder();
//
//         protected override void Awake()
//         {
//             base.Awake();
//             position = cachedTransform.position;
//             rotation = cachedTransform.rotation;
//         }
//
//         public override void OnCreate(Unit u)
//         {
//             base.OnCreate(u);
//             localTime = 0;
//             
//             bufferCount = Mathf.Max(15, (1f / unit.world.deltaTime + 1) * (1 + interpolationBackTime) + 1);
//             buffers = new CircleList<MoveInfo>(bufferCount);
//             
//             var moveInfo = AddMoveInfo();
//             
//             SetPositionAndRotation(moveInfo.position, moveInfo.rotation);
//             unitTransform.onPositionTeleport += OnUnitPositionTeleport;
//             unitTransform.onRotationTeleport += OnUniRotationTeleport;
//             
//             cachedRigidbody = FindObjectOfType<Rigidbody>();
//             cachedRigidbody.position = moveInfo.position + offset;
//             cachedRigidbody.rotation = moveInfo.rotation;
//             cachedRigidbody.transform.SetPositionAndRotation(moveInfo.position + offset, moveInfo.rotation);
//         }
//
//         private void OnUnitPositionTeleport()
//         {
//             isTeleportedPositionThisTick = true;
//         }
//
//         private void OnUniRotationTeleport()
//         {
//             isTeleportedRotationThisTick = true;
//         }
//
//         protected override void OnAfterTick()
//         {
//             base.OnAfterTick();
//             OnUnitMove();
//         }
//
//         private void OnUnitMove()
//         {
//             var moveInfo = AddMoveInfo();
//             isTeleportedPositionThisTick = false;
//             isTeleportedRotationThisTick = false;
//             
//             cachedRigidbody.MovePosition(moveInfo.position + offset);
//             cachedRigidbody.MoveRotation(moveInfo.rotation);
//         }
//
//         private MoveInfo AddMoveInfo()
//         {
//             var info = RequireMoveInfo();
//
//             info.position = unitTransform.position.ToVector3();
//             info.rotation = Quaternion.LookRotation(unitTransform.direction.ToVector3(), Vector3.up);
//             info.teleportPosition = isTeleportedPositionThisTick;
//             info.teleportRotation = isTeleportedRotationThisTick;
//             info.time = unit.world.time;
//             
//             info.receivedTime = localTime;
//             
//             buffers.AddLast(info);
//             
//             var data = new MoverMoveData();
//             data.frame = unit.world.frame;
//             data.position = info.position;
//             data.rotation = info.rotation;
//
//             GameObject go = null;
//             //var go = MoverMoveManager.Instance.AddTickData(unit.id, data);
//             var str = StringUtility.Format("AddMoveInfo: {0}, {1}", unit.world.frame, info);
//             Debug.LogWarning(str, go);
//
//             return info;
//         }
//
//         private MoveInfo RequireMoveInfo()
//         {
//             MoveInfo info;
//             var count = buffers.Count;
//             if (count >= bufferCount)
//             {
//                 info = buffers[0];
//                 info.Clear();
//                 
//                 buffers.RemoveFirst();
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
//             var deltaTime = Time.deltaTime;
//             localTime += deltaTime;
//             
//             var count = buffers.Count;
//             if (count == 0)
//             {
//                 return;
//             }
//             
//             stringBuilder.Clear();
//             stringBuilder.AppendFormat("localTime:{0}, deltaTime:{1}", localTime, deltaTime);
//             
//             var endIndex = count - 1;
//             AdjustServerTime(endIndex);
//             
//             var lerpTime = approximateServerTime - interpolationBackTime;
//             var latestInfo = buffers[endIndex];
//
//             Vector3 targetPosition;
//             Quaternion targetRotation;
//             if (count == 1)
//             {
//                 targetPosition = latestInfo.position;
//                 targetRotation = latestInfo.rotation;
//                 
//                 stringBuilder.AppendFormat("\nCount == 1");
//             }
//             else if (latestInfo.time > lerpTime)
//             {
//                 var index = 0;
//                 for (; index < endIndex; index++)
//                 {
//                     if (lerpTime >= buffers[index].time && lerpTime < buffers[index + 1].time)
//                     {
//                         break;
//                     }
//                 }
//
//                 if (index == endIndex)
//                 {
//                     //Log.Error("Interpolate out of range");
//                     index = endIndex - 1;
//                 }
//                 
//                 var end = buffers[index + 1];
//                 if (end.teleportPosition)
//                 {
//                     targetPosition = end.position;
//                     stringBuilder.AppendFormat("\nInterpolate position: teleport:{0}, start:{1}, end:{2}", lerpTime, end.position, end.position);
//                 }
//                 else
//                 {
//                     var start = buffers[index];
//                     var t = (lerpTime - start.time) / (end.time - start.time);
//                     targetPosition = Vector3.Lerp(start.position, end.position, t);
//
//                     stringBuilder.AppendFormat("\nInterpolate position: lerpTime:{0}, start:{1}, end:{2}, t:{3}, index:{4}", lerpTime, start, end, t, index);
//                 }
//
//                 if (end.teleportRotation)
//                 {
//                     targetRotation = end.rotation;
//                     //stringBuilder.AppendFormat("\nInterpolate rotation: teleport:{0}, start:{1}, end:{2}", lerpTime, end.rotation, end.rotation);
//                 }
//                 else
//                 {
//                     var start = buffers[index];
//                     var t = (lerpTime - start.time) / (end.time - start.time);
//                     targetRotation = Quaternion.Lerp(start.rotation, end.rotation, t);
//
//                     //stringBuilder.AppendFormat("\nInterpolate rotation: lerpTime:{0}, start:{1}, end:{2}, t:{3}, index:{4}", lerpTime, start, end, t, index);
//                 }
//             }
//             else
//             {
//                 //isInExtrapolate = true;
//                 var start = buffers[endIndex - 1];
//                 var end = buffers[endIndex];
//                 var velocity = (end.position - start.position) / (end.time - start.time);
//                 targetPosition = position + velocity * deltaTime;
//                 targetRotation = end.rotation;
//             
//                 stringBuilder.AppendFormat("\n<color=#FF0000>Extrapolate</color>: velocity:{0}, endIndex:{1}", velocity, endIndex);
//             }
//
//             var oldPosition = position;
//             SetPositionAndRotation(targetPosition, targetRotation);
//
//             var speed = Vector3.Distance(oldPosition, targetPosition) / deltaTime;
//             stringBuilder.AppendFormat("\nPosition:{0:F6}, Speed:{1}", targetPosition, speed);
//             
//             var data = new MoverMoveData();
//             data.frame = unit.world.frame;
//             data.position = targetPosition;
//             data.rotation = targetRotation;
//             data.deltaTime = deltaTime;
//             data.speed = speed;
//             GameObject go = null;
//             //go = MoverMoveManager.Instance.AddData(unit.id, data);
//
//             stringBuilder.AppendLine();
//             for (var i = buffers.Count - 1; i >= 0; i--)
//             {
//                 var buffer = buffers[i];
//                 stringBuilder.AppendFormat("\n{0}:{1}, frame:{2}", i, buffer, (int) (buffer.time / unit.world.deltaTime));
//             }
//
//             var s = stringBuilder.ToString();
//             if (speed > 0.1f && (speed > 5.1f || speed < 4.9f))
//             {
//                 Debug.LogError(s, go);
//             }
//             else
//             {
//                 Debug.LogWarning(s, go);
//             }
//         }
//         
//         private void AdjustServerTime(int index)
//         {
//             stringBuilder.Append("\nAdjustServerTime");
//             var info = buffers[index];
//             var time = info.time + (localTime - info.receivedTime);
//             
//             var timeChangeMagnitude = Mathf.Abs(approximateServerTime - time);
//             var timeCorrection = Mathf.Max(0.1f * Time.deltaTime, 0.000244f);
//             
//             var color = "FFFFFF";
//             if (buffers.Count < 3 || timeChangeMagnitude >= 3 || isInCorrection && timeChangeMagnitude <= timeCorrection)
//             {
//                 approximateServerTime = time;
//                 isInCorrection = false;
//                 color = "00FF00";
//             }
//             else if (isInCorrection || timeChangeMagnitude > interpolationBackTime * 0.5f)
//             {
//                 isInCorrection = true;
//                 var scale = timeChangeMagnitude / (interpolationBackTime * 0.5f);
//                 var multi = timeChangeMagnitude / timeCorrection;
//                 var correction = timeCorrection * (scale * (multi - 1) + 1);
//                 stringBuilder.AppendFormat(", correction:{0}", correction);
//                 
//                 if (approximateServerTime < time)
//                 {
//                     approximateServerTime += correction;
//                     color = "0000FF";
//                 }
//                 else
//                 {
//                     approximateServerTime -= correction;
//                     color = "FF0000";
//                 }
//             }
//              
//             stringBuilder.AppendFormat(", <color=#{0}>timeChangeMagnitude:{1}, timeCorrection:{2}, time:{3}, approximateServerTime:{4}</color>", color, timeChangeMagnitude, timeCorrection, time, approximateServerTime);
//         }
//
//         private void SetPositionAndRotation(Vector3 newPosition, Quaternion newRotation)
//         {
//             position = newPosition;
//             rotation = newRotation;
//             cachedTransform.SetPositionAndRotation(position, rotation);
//         }
//     }
//
//     public abstract class MoveInfoBase
//     {
//         public Vector3 position;
//         public Quaternion rotation;
//         public bool teleportPosition;
//         public bool teleportRotation;
//
//         public virtual void Clear()
//         {
//             position = Vector3.zero;
//             rotation = Quaternion.identity;
//             teleportPosition = false;
//             teleportRotation = false;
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
//             return string.Format("position:{0:F6}, time:{1}, receivedTime:{2}", position, time, receivedTime);
//         }
//     }
// }