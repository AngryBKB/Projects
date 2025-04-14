using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples
{
    // temporary periodic ability
    [CreateAssetMenu(menuName = "GameplayAbilities/Custom/Abilities/GA_Ability2", fileName = nameof(GA_Ability2))]
    public class GA_Ability2 : RPGGameplayAbility
    {
        [Header("Custom")]
        public GameplayEffect getMain;
        public GameplayEffect geStacking;

        private ActiveGameplayEffectHandle getMainHandle;
        private ActiveGameplayEffectHandle geStackingHandle;
        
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

            getMainHandle = ApplyGameplayEffectToOwner(handle, actorInfo, getMain, GetAbilityLevel(handle, actorInfo));
        }

        protected override void OnEndAbility(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, bool wasCancelled)
        {
            var abilitySystemComponent = actorInfo.abilitySystemComponent;
            abilitySystemComponent.UnregisterPeriodicGameplayEffectExecuteOnSelf(OnPeriodicGameplayEffectExecuteOnSelf);

            if (geStackingHandle.isValid)
            {
                abilitySystemComponent.RemoveActiveGameplayEffect(geStackingHandle);
            }
            
            //base.OnEndAbility(handle, actorInfo, wasCancelled);
        }

        private void OnPeriodicGameplayEffectExecuteOnSelf(AbilitySystemComponent abilitySystemComponent, GameplayEffectSpec spec, ActiveGameplayEffectHandle handle)
        {
            if (getMainHandle != handle)
            {
                return;
            }
            
            var actorInfo = GetCurrentActorInfo();
            geStackingHandle = ApplyGameplayEffectToOwner(GetCurrentAbilitySpecHandle(), actorInfo, geStacking, GetAbilityLevel());
        }

        private void OnActiveGameplayEffectRemoved(ActiveGameplayEffect activeEffect)
        {
            if (activeEffect.handle == getMainHandle)
            {
                EndAbility(GetCurrentAbilitySpecHandle(), GetCurrentActorInfo());
            }
        }
    }
}