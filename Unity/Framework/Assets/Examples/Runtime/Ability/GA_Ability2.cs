using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples
{
    // temporary periodic ability
    [CreateAssetMenu(menuName = "GameplayAbilities/Custom/Abilities/GA_Ability2", fileName = nameof(GA_Ability2))]
    public class GA_Ability2 : RPGGameplayAbility
    {
        [Header("Custom")]
        [SerializeField]
        private GameplayEffect geMain;
        
        [SerializeField]
        private GameplayEffect geStacking;

        private ActiveGameplayEffectHandle geMainHandle = ActiveGameplayEffectHandle.empty;
        private ActiveGameplayEffectHandle geStackingHandle = ActiveGameplayEffectHandle.empty;
        
        protected override void ActivateAbility(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, in GameplayEventData eventData)
        {
            //base.ActivateAbility(handle, actorInfo, in eventData);
            if (!CommitAbility(handle, actorInfo))
            {
                EndAbility(handle, actorInfo);
                return;
            }

            var abilitySystemComponent = actorInfo.abilitySystemComponent;
            abilitySystemComponent.RegisterPeriodicGameplayEffectExecuteOnSelf(OnPeriodicGameplayEffectExecuteOnSelf);
            abilitySystemComponent.RegisterActiveGameplayEffectRemoved(OnActiveGameplayEffectRemoved);

            geMainHandle = ApplyGameplayEffectToOwner(handle, actorInfo, geMain, GetAbilityLevel(handle, actorInfo));
        }

        protected override void OnEndAbility(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, bool wasCancelled)
        {
            var abilitySystemComponent = actorInfo.abilitySystemComponent;
            abilitySystemComponent.UnregisterPeriodicGameplayEffectExecuteOnSelf(OnPeriodicGameplayEffectExecuteOnSelf);

            if (geStackingHandle.isValid)
            {
                abilitySystemComponent.RemoveActiveGameplayEffect(geStackingHandle);
            }
            
            base.OnEndAbility(handle, actorInfo, wasCancelled);
        }

        private void OnPeriodicGameplayEffectExecuteOnSelf(AbilitySystemComponent abilitySystemComponent, GameplayEffectSpec spec, ActiveGameplayEffectHandle handle)
        {
            if (geMainHandle == handle || spec.GetGameplayEffect() == geMain && spec.GetContext().GetAbility() == this)
            {
                geStackingHandle = ApplyGameplayEffectToOwner(currentSpecHandle, currentActorInfo, geStacking, spec.GetLevel());
            }
        }

        private void OnActiveGameplayEffectRemoved(ActiveGameplayEffect activeEffect)
        {
            if (activeEffect.handle == geMainHandle || activeEffect.spec.GetGameplayEffect() == geMain && activeEffect.spec.GetContext().GetAbility() == this)
            {
                EndAbility(currentSpecHandle, currentActorInfo);
            }
        }

        protected override void Clear()
        {
            geMainHandle = ActiveGameplayEffectHandle.empty;
            geStackingHandle = ActiveGameplayEffectHandle.empty;
            base.Clear();
        }
    }
}