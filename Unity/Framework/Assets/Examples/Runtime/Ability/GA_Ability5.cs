using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples
{
    // add physical shield
    [CreateAssetMenu(menuName = "GameplayAbilities/Custom/Abilities/GA_Ability5", fileName = nameof(GA_Ability5))]
    public class GA_Ability5 : RPGGameplayAbility
    {
        [SerializeField]
        private GameplayEffect gameplayEffect;

        [SerializeField]
        private Test.TestA testA;
        
        private ActiveGameplayEffectHandle activeGameplayEffectHandle;
        
        public GA_Ability5(){
            activationPolicy = RPGAbilityActivationPolicy.OnSpawn;
        }

        protected override void ActivateAbility(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, in GameplayEventData eventData)
        {
            //base.ActivateAbility(handle, actorInfo, in eventData);

            var timeTask = AbilityTask_WaitDelay.WaitDelay(this, 3, 0);
            timeTask.onReceived += _ =>
            {
                if (activeGameplayEffectHandle.isValid)
                {
                    actorInfo.abilitySystemComponent.RemoveActiveGameplayEffect(activeGameplayEffectHandle);
                }

                activeGameplayEffectHandle = ApplyGameplayEffectToOwner(handle, actorInfo, gameplayEffect, GetAbilityLevel(handle, actorInfo));
            };

            var eventTask = AbilityTask_WaitGameplayEvent.WaitGameplayEvent(this, RPGGameplayTags.Event_Damage_Taken, true, 0);
            eventTask.onReceived += (in GameplayEventData payload) =>
            {
                var damageData = (RPGDamageData)payload.optionalObject;
                if (damageData.damageTo == RPGDamageTo.Self)
                {
                    timeTask.ResetTime();
                }
            };
        }
    }
}