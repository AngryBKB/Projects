using Framework.GameplayAbilities;
using Framework.GameplayTags;
using UnityEngine;

namespace Examples
{
    public abstract class RPGGameplayAbilityWithCooldown : RPGGameplayAbility
    {
        [Header("Cooldowns")]
        public GameplayTagContainer cooldownTags;
        public ScalableFloat cooldownDuration;

        public override GameplayTagContainer GetCooldownTags()
        {
            var tags = new GameplayTagContainer();
            
            var baseTags = base.GetCooldownTags();
            if (!baseTags.IsEmpty)
            {
                tags.AddTags(baseTags);
            }

            tags.AddTags(cooldownTags);
            return tags;
        }
        
        protected override ActiveGameplayEffectHandle ApplyCooldown(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo)
        {
            if (cooldownGameplayEffect != null)
            {
                var level = GetAbilityLevel(handle, actorInfo);
                var specHandle = MakeOutgoingGameplayEffectSpec(handle, actorInfo, cooldownGameplayEffect, level);
                if (specHandle.IsValid())
                {
                    var spec = specHandle.Get();
                    spec.dynamicGrantedTags.AddTags(cooldownTags);
                    spec.SetSetByCallerTagMagnitude(RPGGameplayTags.Ability_Common_Cooldown, cooldownDuration.GetValueAtLevel(level));
                    return ApplyGameplayEffectToOwner(handle, actorInfo, specHandle);
                }
            }
            
            return ActiveGameplayEffectHandle.empty;
        }
    }
}