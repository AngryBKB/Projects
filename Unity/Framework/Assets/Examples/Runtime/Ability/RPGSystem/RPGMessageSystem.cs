using System;
using System.Collections.Generic;
using Framework.Gameplay;
using Framework.GameplayAbilities;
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
            if (!gameplayTag.IsValid || onRPGMessage == null)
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
            if (!gameplayTag.IsValid || onRPGMessage == null)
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
            var initialTag = true;
            for (var tag = gameplayTag; tag.IsValid; tag = tag.RequestDirectParent())
            {
                if (!registerListeners.TryGetValue(tag, out var temp))
                {
                    continue;
                }
                
                var listeners = ListPool<RPGMessageListener>.Get();
                listeners.AddRange(temp);
                
                foreach (var listener in listeners)
                {
                    if (initialTag || listener.match == RPGMessageMatch.Partial)
                    {
                        listener.onRPGMessage.Invoke(gameplayTag, in message);
                    }
                }
                
                ListPool<RPGMessageListener>.Release(listeners);
                
                initialTag = false;
            }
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

    public readonly struct RPGMessageListener : IEquatable<RPGMessageListener>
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
        public readonly Actor instigator;
        public readonly Actor target;
        public readonly IGameplayCustomData optional;
        
        public RPGMessage(Actor instigator, Actor target)
        {
            this.instigator = instigator;
            this.target = target;
            optional = null;
        }

        public RPGMessage(Actor instigator, Actor target, IGameplayCustomData optional = null)
        {
            this.instigator = instigator;
            this.target = target;
            this.optional = optional;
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