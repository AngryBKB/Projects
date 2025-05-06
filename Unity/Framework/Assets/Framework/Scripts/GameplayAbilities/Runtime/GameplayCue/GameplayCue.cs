using System;
using System.Collections.Generic;
using Framework.Gameplay;
using Framework.GameplayTags;

namespace Framework.GameplayAbilities
{
    public struct GameplayCueNotifyData
    {
        public GameplayTag gameplayCueTag;
        public string gameplayCueNotifyPath;
        public object gameplayCueNotifyClass;
        public int parentIndex;
    }
    
    public readonly struct GameplayCueNotifyActorKey : IEquatable<GameplayCueNotifyActorKey>
    {
        public readonly Actor target;
        public readonly GameplayCueNotify_Actor notifyClass;
        public readonly Actor instigator;
        public readonly object source;

        private static readonly GameplayCueNotifyActorKey emptyKey = new GameplayCueNotifyActorKey();

        public static GameplayCueNotifyActorKey empty
        {
            get
            {
                return emptyKey;
            }
        }
        
        public GameplayCueNotifyActorKey(Actor target, GameplayCueNotify_Actor notifyClass, Actor instigator, object source)
        {
            this.target = target;
            this.notifyClass = notifyClass;
            this.instigator = instigator;
            this.source = source;
        }

        public override bool Equals(object obj)
        {
            return obj is GameplayCueNotifyActorKey other && Equals(other);
        }

        public bool Equals(GameplayCueNotifyActorKey other)
        {
            return target == other.target && notifyClass == other.notifyClass && instigator == other.instigator && source == other.source;
        }

        public static bool operator ==(GameplayCueNotifyActorKey left, GameplayCueNotifyActorKey right)
        {
            return left.target == right.target && left.notifyClass == right.notifyClass && left.instigator == right.instigator && left.source == right.source;
        }

        public static bool operator !=(GameplayCueNotifyActorKey left, GameplayCueNotifyActorKey right)
        {
            return !(left == right);
        }

        public override int GetHashCode()
        {
            var hash = HashCode.Combine(target.GetHashCode(), notifyClass.GetHashCode());
            if (instigator != null)
            {
                hash = HashCode.Combine(hash, instigator.GetHashCode());
            }

            if (source != null)
            {
                hash = HashCode.Combine(hash, source.GetHashCode());
            }

            return hash;
        }

        public static readonly Compare compare = new Compare();

        public class Compare : IEqualityComparer<GameplayCueNotifyActorKey>
        {
            public bool Equals(GameplayCueNotifyActorKey x, GameplayCueNotifyActorKey y)
            {
                return x == y;
            }

            public int GetHashCode(GameplayCueNotifyActorKey key)
            {
                return key.GetHashCode();
            }
        }
    }

    /** Indicates what type of action happened to a specific gameplay cue tag. Sometimes you will get multiple events at once */
    public enum GameplayCueEvent
    {
        /** Called when GameplayCue is activated */
        OnActive,

        /** Called when GameplayCue is active, even if it wasn't actually just applied (Join in progress, etc) */
        WhileActive,

        /** Called when a GameplayCue is executed: instant effects or periodic tick */
        Executed,

        /** Called when GameplayCue is removed */
        Removed
    }
}