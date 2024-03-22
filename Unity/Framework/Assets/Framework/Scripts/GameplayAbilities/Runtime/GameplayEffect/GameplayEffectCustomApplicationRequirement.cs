using UnityEngine;

namespace Framework.GameplayAbilities
{
    public abstract class GameplayEffectCustomApplicationRequirement : ScriptableObject
    {
        public abstract bool CanApplyGameplayEffect(GameplayEffect gameplayEffect, GameplayEffectSpec spec, AbilitySystemComponent abilitySystemComponent);
    }
}