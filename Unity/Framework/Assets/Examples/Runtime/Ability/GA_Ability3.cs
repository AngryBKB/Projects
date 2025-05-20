using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples
{
    // increases Armor on taken damage
    [CreateAssetMenu(menuName = "GameplayAbilities/Custom/Abilities/GA_Ability3", fileName = nameof(GA_Ability3))]
    public class GA_Ability3 : RPGGameplayAbility
    {
        [SerializeField]
        private GameplayEffect gameplayEffect;

        private GameplayEffectSpecHandle specHandle;
        
        public GA_Ability3()
        {
            activationPolicy = RPGAbilityActivationPolicy.OnSpawn;
        }

        protected override void ActivateAbility(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, in GameplayEventData eventData)
        {
            //base.ActivateAbility(handle, actorInfo, in eventData);
            var task = AbilityTask_WaitGameplayEvent.WaitGameplayEvent(this, RPGGameplayTags.Event_Damage, true, 0);
            task.onReceived += OnReceived;

            specHandle = MakeOutgoingGameplayEffectSpec(handle, actorInfo, gameplayEffect, GetAbilityLevel());
        }

        private void OnReceived(in GameplayEventData payload)
        {
            var damageData = (RPGDamageData)payload.optionalObject;
            if (damageData.damageTo == RPGDamageTo.Self && damageData.damageDone > 0)
            {
                ApplyGameplayEffectToOwner(GetCurrentAbilitySpecHandle(), GetCurrentActorInfo(), specHandle);
            }
        }

        protected override void Clear()
        {
            specHandle = GameplayEffectSpecHandle.empty;
            base.Clear();
        }
    }
}