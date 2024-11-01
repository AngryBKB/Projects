// using System;
// using System.Collections.Generic;
//
// namespace Examples
// {
//     public delegate void EventDelegate(params object[] args);
//     public delegate void EventDelegate<in V0>(V0 arg0);
//     public delegate void EventDelegate<in V0, in V1>(V0 arg0, V1 arg1);
//     public delegate void EventDelegate<in V0, in V1, in V2>(V0 arg0, V1 arg1, V2 arg2);
//     public delegate void EventDelegate<in V0, in V1, in V2, in V3>(V0 arg0, V1 arg1, V2 arg2, V3 arg3);
//     public delegate void EventDelegate<in V0, in V1, in V2, in V3, in V4>(V0 arg0, V1 arg1, V2 arg2, V3 arg3, V4 arg4);
//
//     public class GameEvent<T>
//     {
//         private readonly Dictionary<GameEventKey, EventContainer> eventContainers = new Dictionary<GameEventKey, EventContainer>(GameEventKey.comparer);
//
//         public bool Add(T key, EventDelegate onEvent)
//         {
//             var eventKey = new GameEventKey(key);
//             if (!eventContainers.TryGetValue(eventKey, out var container))
//             {
//                 container = new EventContainer();
//                 eventContainers.Add(eventKey, container);
//             }
//
//             return container.Add(onEvent);
//         }
//
//         public void Remove(T key, EventDelegate onEvent)
//         {
//             var eventKey = new GameEventKey(key);
//             if (!eventContainers.TryGetValue(eventKey, out var container))
//             {
//                 return;
//             }
//
//             if (container.Remove(onEvent))
//             {
//                 return;
//             }
//
//             eventContainers.Remove(eventKey);
//         }
//
//         public void Remove(T key)
//         {
//             var eventKey = new GameEventKey(key);
//             eventContainers.Remove(eventKey);
//         }
//
//         public void Dispatch(T key, params object[] args)
//         {
//             var eventKey = new GameEventKey(key);
//             if (eventContainers.TryGetValue(eventKey, out var container))
//             {
//                 container.Action(args);
//             }
//         }
//
//         public bool Add<V0>(T key, EventDelegate<V0> onEvent)
//         {
//             var eventKey = new GameEventKey(key, typeof(V0));
//             if (!eventContainers.TryGetValue(eventKey, out var container))
//             {
//                 container = new EventContainer();
//                 eventContainers.Add(eventKey, container);
//             }
//
//             return container.Add(onEvent);
//         }
//
//         public void Remove<V0>(T key, EventDelegate<V0> onEvent)
//         {
//             var eventKey = new GameEventKey(key, typeof(V0));
//             if (!eventContainers.TryGetValue(eventKey, out var container))
//             {
//                 return;
//             }
//
//             if (container.Remove(onEvent))
//             {
//                 return;
//             }
//
//             eventContainers.Remove(eventKey);
//         }
//
//         public void Remove<V0>(T key)
//         {
//             var eventKey = new GameEventKey(key, typeof(V0));
//             eventContainers.Remove(eventKey);
//         }
//
//         public void Dispatch<V0>(T key, V0 arg0)
//         {
//             var eventKey = new GameEventKey(key, typeof(V0));
//             if (eventContainers.TryGetValue(eventKey, out var container))
//             {
//                 container.Action(arg0);
//             }
//         }
//
//         public void Clear()
//         {
//             eventContainers.Clear();
//         }
//
//         public void Dispose()
//         {
//             Clear();
//         }
//
//         private readonly struct GameEventKey
//         {
//             private readonly int key;
//
//             public GameEventKey(T key)
//             {
//                 this.key = key.GetHashCode();
//             }
//             
//             public GameEventKey(T key, Type type0)
//             {
//                 this.key = HashCode.Combine(key, type0);
//             }
//             
//             public GameEventKey(T key, Type type0, Type type1)
//             {
//                 this.key = HashCode.Combine(key, type0, type1);
//             }
//             
//             public GameEventKey(T key, Type type0, Type type1, Type type2)
//             {
//                 this.key = HashCode.Combine(key, type0, type1, type2);
//             }
//                         
//             public GameEventKey(T key, Type type0, Type type1, Type type2, Type type3)
//             {
//                 this.key = HashCode.Combine(key, type0, type1, type2, type3);
//             }
//             
//             public GameEventKey(T key, Type type0, Type type1, Type type2, Type type3, Type type4)
//             {
//                 this.key = HashCode.Combine(key, type0, type1, type2, type3, type4);
//             }
//
//             public static bool operator ==(GameEventKey left, GameEventKey right)
//             {
//                 return left.key == right.key;
//             }
//
//             public static bool operator !=(GameEventKey left, GameEventKey right)
//             {
//                 return !(left == right);
//             }
//
//             public override bool Equals(object obj)
//             {
//                 return obj is GameEventKey other && Equals(other);
//             }
//
//             private bool Equals(GameEventKey other)
//             {
//                 return other.key == key;
//             }
//
//             public override int GetHashCode()
//             {
//                 return key;
//             }
//
//             public static readonly Comparer comparer = new Comparer();
//             public class Comparer : EqualityComparer<GameEventKey>
//             {
//                 public override bool Equals(GameEventKey x, GameEventKey y)
//                 {
//                     return x == y;
//                 }
//
//                 public override int GetHashCode(GameEventKey key)
//                 {
//                     return key.GetHashCode();
//                 }
//             }
//         }
//
//         private class EventContainer
//         {
//             private readonly HashSet<Delegate> events = new HashSet<Delegate>();
//             
//             public bool Add(EventDelegate onEvent)
//             {
//                 return events.Add(onEvent);
//             }
//
//             public bool Remove(EventDelegate onEvent)
//             {
//                 events.Remove(onEvent);
//                 return events.Count > 0;
//             }
//             
//             public void Action(params object[] args)
//             {
//                 foreach (var onEvent in events)
//                 {
//                     if (onEvent is EventDelegate e)
//                     {
//                         e.Invoke(args);
//                     }
//                 }
//             }
//
//             public bool Add<V0>(EventDelegate<V0> onEvent)
//             {
//                 return events.Add(onEvent);
//             }
//
//             public bool Remove<V0>(EventDelegate<V0> onEvent)
//             {
//                 events.Remove(onEvent);
//                 return events.Count > 0;
//             }
//             
//             public void Action<V0>(V0 arg0)
//             {
//                 foreach (var onEvent in events)
//                 {
//                     if (onEvent is EventDelegate<V0> e)
//                     {
//                         e.Invoke(arg0);
//                     }
//                 }
//             }
//
//             public void RemoveAll()
//             {
//                 events.Clear();
//             }
//         }
//     }
// }