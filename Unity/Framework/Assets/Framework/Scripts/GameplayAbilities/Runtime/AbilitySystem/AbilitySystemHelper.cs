using System.Runtime.CompilerServices;
using Framework.GameplayTags;
using Framework.Logger;

namespace Framework.GameplayAbilities
{
    public static class AbilitySystemHelper
    {
        public static void SendGameplayEventToActor(Actor actor, GameplayTag eventTag, GameplayEventData eventData)
        {
            var abilitySystemComponent = GetAbilitySystemComponentFromActor(actor);
            if (abilitySystemComponent != null)
            {
                abilitySystemComponent.HandleGameplayEvent(eventTag, eventData);
            }
            else
            {
                Log.Error("AbilitySystemHelper.SendGameplayEventToActor: Invalid ability system component retrieved from Actor {0}. EventTag was {1}", actor.name, eventTag.ToString());
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        public static AbilitySystemComponent GetAbilitySystemComponentFromActor(Actor actor)
        {
            if (actor == null)
            {
                return null;
            }

            if (actor is IAbilitySystemInterface abilitySystemInterface)
            {
                return abilitySystemInterface.GetAbilitySystemComponent();
            }

            Log.Warning("GetAbilitySystemComponentFromActor called on {0} that is not IAbilitySystemInterface. This slow!", actor.name);
            return actor.GetComponent<AbilitySystemComponent>();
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

        public static bool CanChanceApply(float chance)
        {
            if (chance <= 0)
            {
                return false;
            }
            
            if (chance < 1)
            {
                var random = UnityEngine.Random.Range(0, 1);
                if (random > chance)
                {
                    return false;
                }
            }
            
            return true;
        }
    }
}