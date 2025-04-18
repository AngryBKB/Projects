using Framework.GameplayAbilities;
using Framework.Logger;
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
            Log.ErrorFormat("{0}:{1}", nameof(GA_Ability2), GetInstanceID());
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
            
            //base.OnEndAbility(handle, actorInfo, wasCancelled);
        }

        private void OnPeriodicGameplayEffectExecuteOnSelf(AbilitySystemComponent abilitySystemComponent, GameplayEffectSpec spec, ActiveGameplayEffectHandle handle)
        {
            if (geMainHandle != handle)
            {
                return;
            }
            
            geStackingHandle = ApplyGameplayEffectToOwner(currentSpecHandle, currentActorInfo, geStacking, spec.GetLevel());
        }

        private void OnActiveGameplayEffectRemoved(ActiveGameplayEffect activeEffect)
        {
            if (activeEffect.handle == geMainHandle)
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