using System.Collections.Generic;
using Framework.Gameplay;
using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples
{
    // aura ability
    [CreateAssetMenu(menuName = "GameplayAbilities/Custom/Abilities/GA_Ability4", fileName = nameof(GA_Ability4))]
    public class GA_Ability4 : RPGGameplayAbility
    {
        [SerializeField]
        private RPGGameplayAbilityAuraActor auraActor;

        [SerializeField]
        private GameplayEffect friendlyGameplayEffect;
        
        [SerializeField]
        private GameplayEffect otherGameplayEffect;

        private readonly Dictionary<AbilitySystemComponent, ActiveGameplayEffectHandle> appliedEffectHandles = new Dictionary<AbilitySystemComponent, ActiveGameplayEffectHandle>();
        
        protected override void ActivateAbility(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, in GameplayEventData eventData)
        {
            //base.ActivateAbility(handle, actorInfo, in eventData);
            var task = AbilityTask_WaitAuraEvent.WaitAuraEvent(this, auraActor);

            var character = (RPGCharacter)GetAvatarActorFromActorInfo();
            task.auraActor.SetParent(character.GetAuraAttachment());
            
            task.onActorEnter += actor =>
            {
                var abilitySystemComponent = (RPGAbilitySystemComponent)AbilitySystemHelper.GetAbilitySystemComponentFromActor(actor);
                if (abilitySystemComponent != null && !appliedEffectHandles.ContainsKey(abilitySystemComponent))
                {
                    var attitude = GenericTeamUtils.GetTeamAttitudeTowards(abilitySystemComponent, actor);
                    var gameplayEffect = attitude == TeamAttitude.Friendly ? friendlyGameplayEffect : otherGameplayEffect;
     
                    var activeHandle = ApplyGameplayEffectToTarget(handle, actorInfo, abilitySystemComponent, gameplayEffect, GetAbilityLevel(handle, actorInfo));
                    if (activeHandle.isValid)
                    {
                        appliedEffectHandles.Add(abilitySystemComponent, activeHandle);
                    }
                }
            };
            
            task.onActorExit += actor =>
            {
                var abilitySystemComponent = AbilitySystemHelper.GetAbilitySystemComponentFromActor(actor);
                if (abilitySystemComponent != null && appliedEffectHandles.TryGetValue(abilitySystemComponent, out var activeHandle))
                {
                    abilitySystemComponent.RemoveActiveGameplayEffect(activeHandle);
                }
            };
        }

        protected override void OnEndAbility(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, bool wasCancelled)
        {
            foreach (var kv in appliedEffectHandles)
            {
                kv.Key.RemoveActiveGameplayEffect(kv.Value);
            }
            
            appliedEffectHandles.Clear();
            base.OnEndAbility(handle, actorInfo, wasCancelled);
        }

        protected override void Clear()
        {
            appliedEffectHandles.Clear();
            base.Clear();
        }
    }
}