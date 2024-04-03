using System;
using System.Collections.Generic;
using Framework.Gameplay;
using Framework.GameplayTags;
using Framework.Pool;

namespace Examples
{
    public delegate void RPGMessageDelegate(GameplayTag gameplayTag, in RPGMessage message);
    
    public class RPGMessageSystem
    {
        private readonly Dictionary<GameplayTag, HashSet<RPGMessageListener>> registerListeners = new Dictionary<GameplayTag, HashSet<RPGMessageListener>>(16, GameplayTag.comparer);

        public void RegisterListener(GameplayTag gameplayTag, RPGMessageDelegate onRPGMessage, RPGMessageMatch match = RPGMessageMatch.Partial)
        {
            if (onRPGMessage == null)
            {
                return;
            }
            
            if (!registerListeners.TryGetValue(gameplayTag, out var listeners))
            {
                listeners = CachePool.Get<HashSet<RPGMessageListener>>(nameof(RPGMessageSystem));
                if (listeners == null)
                {
                    listeners = new HashSet<RPGMessageListener>(16, RPGMessageListener.comparer);
                }
                
                registerListeners.Add(gameplayTag, listeners);
            }

            var messageListener = new RPGMessageListener(onRPGMessage, match);
            listeners.Add(messageListener);
        }

        public void UnregisterListener(GameplayTag gameplayTag, RPGMessageDelegate onRPGMessage, RPGMessageMatch match = RPGMessageMatch.Partial)
        {
            if (onRPGMessage == null)
            {
                return;
            }
            
            if (!registerListeners.TryGetValue(gameplayTag, out var listeners))
            {
                return;
            }
            
            var messageListener = new RPGMessageListener(onRPGMessage, match);
            listeners.Remove(messageListener);

            if (listeners.Count == 0)
            {
                registerListeners.Remove(gameplayTag);
                CachePool.Cache(nameof(RPGMessageSystem), listeners);
            }
        }

        public void BroadcastMessage(GameplayTag gameplayTag, in RPGMessage message)
        {
            if (!registerListeners.TryGetValue(gameplayTag, out var temp))
            {
                return;
            }

            var listeners = ListPool<RPGMessageListener>.Get();
            listeners.AddRange(temp);
            
            var initialTag = true;
            for (var tag = gameplayTag; tag.IsValid; tag = tag.RequestDirectParent())
            {
                foreach (var listener in listeners)
                {
                    if (initialTag || listener.match == RPGMessageMatch.Partial)
                    {
                        listener.onRPGMessage.Invoke(gameplayTag, in message);
                    }
                }
                
                initialTag = false;
            }

            ListPool<RPGMessageListener>.Release(listeners);
        }

        public void Dispose()
        {
            foreach (var listeners in registerListeners.Values)
            {
                listeners.Clear();
                CachePool.Cache(nameof(RPGMessageSystem), listeners);
            }
            
            registerListeners.Clear();
        }
    }

    public readonly struct RPGMessageListener
    {
        public readonly RPGMessageDelegate onRPGMessage;
        public readonly RPGMessageMatch match;

        public RPGMessageListener(RPGMessageDelegate onRPGMessage, RPGMessageMatch match)
        {
            this.onRPGMessage = onRPGMessage;
            this.match = match;
        }

        public override bool Equals(object obj)
        {
            return obj is RPGMessageListener other && Equals(other);
        }

        public bool Equals(RPGMessageListener other)
        {
            return other.onRPGMessage == onRPGMessage && other.match == match;
        }

        public static bool operator ==(RPGMessageListener left, RPGMessageListener right)
        {
            return left.onRPGMessage == right.onRPGMessage && left.match == right.match;
        }

        public static bool operator !=(RPGMessageListener left, RPGMessageListener right)
        {
            return !(left == right);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(onRPGMessage, (int)match);
        }
        
        public static readonly Comparer comparer = new Comparer();
        public class Comparer : IEqualityComparer<RPGMessageListener>
        {
            public bool Equals(RPGMessageListener x, RPGMessageListener y)
            {
                return x.Equals(y);
            }

            public int GetHashCode(RPGMessageListener listener)
            {
                return listener.GetHashCode();
            }
        }
    }

    public readonly struct RPGMessage
    {
        public readonly object instigator;
        public readonly Actor target;
        public readonly ValueType optionalValue;
        public readonly ValueType optionalValue2;
        public readonly object optional;
        public readonly object optional2;
        
        public RPGMessage(object instigator, Actor target)
        {
            this.instigator = instigator;
            this.target = target;
            optionalValue = default;
            optionalValue2 = default;
            optional = null;
            optional2 = null;
        }

        public RPGMessage(object instigator, Actor target, ValueType optionalValue, ValueType optionalValue2, object optional = null, object optional2 = null)
        {
            this.instigator = instigator;
            this.target = target;
            this.optionalValue = optionalValue;
            this.optionalValue2 = optionalValue2;
            this.optional = optional;
            this.optional2 = optional2;
        }
    }
    
    // Match rule for message listeners
    public enum RPGMessageMatch
    {
        // An exact match will only receive messages with exactly the same channel
        // (e.g., registering for "A.B" will match a broadcast of A.B but not A.B.C)
        Exact,

        // A partial match will receive any messages rooted in the same channel
        // (e.g., registering for "A.B" will match a broadcast of A.B as well as A.B.C)
        Partial
    };

}