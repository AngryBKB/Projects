using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Gameplay;
using Framework.Pool;

namespace Framework.GameplayAbilities
{
    public static class AbilitySystemHelper
    {
        public static void SendGameplayEventToActor(Actor actor, in GameplayEventData eventData)
        {
            var abilitySystemComponent = GetAbilitySystemComponentFromActor(actor);
            if (abilitySystemComponent != null)
            {
                abilitySystemComponent.HandleGameplayEvent(in eventData);
            }
            else
            {
                if (AbilitySystemLog.IsErrorAllowed())
                {
                    AbilitySystemLog.Error("AbilitySystemHelper.SendGameplayEventToActor: Invalid ability system component retrieved from Actor {0}. EventTag was {1}", actor.name, eventData.eventTag.ToString());
                }
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        public static AbilitySystemComponent GetAbilitySystemComponentFromActor(Actor actor)
        {
            if (actor is IAbilitySystemInterface abilitySystemInterface)
            {
                return abilitySystemInterface.GetAbilitySystemComponent();
            }
            
            if (actor == null)
            {
                return null;
            }
            
            if (AbilitySystemLog.IsWarningAllowed())
            {
                AbilitySystemLog.Warning("GetAbilitySystemComponentFromActor called on {0} that is not IAbilitySystemInterface. This slow!", actor.name);
            }
            
            return actor.GetComponent<AbilitySystemComponent>();
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static T GetAbilitySystemComponentFromActor<T>(Actor actor) where T : AbilitySystemComponent
        {
            var abilitySystemComponent = GetAbilitySystemComponentFromActor(actor);
            return (T)abilitySystemComponent;
        }
        
        public static int GetAbilityLevel(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo)
        {
            if (actorInfo != null)
            {
                var abilitySystemComponent = actorInfo.abilitySystemComponent;
                if (abilitySystemComponent != null)
                {
                    var spec = abilitySystemComponent.FindAbilitySpecFromHandle(handle);
                    if (spec != null)
                    {
                        return spec.level;
                    }
                }
            }
            
            return 1;
        }

        public static void SetAbilityLevel(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, int level)
        {
            if (actorInfo != null)
            {
                var abilitySystemComponent = actorInfo.abilitySystemComponent;
                if (abilitySystemComponent != null)
                {
                    var spec = abilitySystemComponent.FindAbilitySpecFromHandle(handle);
                    if (spec != null)
                    {
                        spec.SetLevel(level);
                    }
                }
            }
        }

        public static bool CanChanceApply(float chance)
        {
            if (chance <= 0)
            {
                return false;
            }

            if (chance >= 1)
            {
                return true;
            }

            var random = UnityEngine.Random.Range(0f, 1f);
            return random <= chance;
        }
        
        public static void CopyList<T>(ref List<T> list, IReadOnlyCollection<T> other, bool createFromPool = false)
        {
            if (other != null && other.Count > 0)
            {
                if (list == null)
                {
                    if (createFromPool)
                    {
                        list = ListPool<T>.Get();
                        list.AddRange(other);
                    }
                    else
                    {
                        list = new List<T>(other);
                    }
                }
                else
                {
                    list.Clear();
                    list.AddRange(other);
                }
            }
            else if (list != null)
            {
                list.Clear();
            }
        }
        
        public static void CopyDict<TK, TV>(ref Dictionary<TK, TV> dict, IReadOnlyDictionary<TK, TV> other, IEqualityComparer<TK> comparer = null)
        {
            if (other != null && other.Count > 0)
            {
                if (dict == null)
                {
                    dict = new Dictionary<TK, TV>(other, comparer);
                }
                else
                {
                    dict.Clear();
                    foreach (var kv in other)
                    {
                        dict.Add(kv.Key, kv.Value);
                    }
                }
            }
            else if (dict != null)
            {
                dict.Clear();
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        public static bool IsNearlyZero(float value)
        {
            return Math.Abs(value) <= 1E-8;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static bool IsNearlyEqual(float a, float b)
        {
            return Math.Abs(a - b) <= 1E-8;
        }
    }
}