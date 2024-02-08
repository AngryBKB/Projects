using UnityEngine;

namespace Framework.GameplayAbilities
{
    public abstract class GameplayEffectCustomApplicationRequirement : ScriptableObject
    {
        public virtual bool CanApplyGameplayEffect(GameplayEffect gameplayEffect, GameplayEffectSpec spec, AbilitySystemComponent abilitySystemComponent)
        {
            return true;
        }
    }
}