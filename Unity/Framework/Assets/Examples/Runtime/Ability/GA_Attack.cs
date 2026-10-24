using Framework.GameplayAbilities;
using Framework.GameplayTags;
using UnityEngine;

namespace Examples
{
    public class GA_Attack : RPGGameplayAbility
    {
        [Header("Custom")]
        [SerializeField]
        private GameplayAbilityTargetActor targetActor;
        
        [SerializeField]
        private GameplayEffect attackEffect;
        
        GA_Attack()
        { 
            instancingPolicy = GameplayAbilityInstancingPolicy.InstancedPerActor;
        }
        
        protected override void ActivateAbility(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, in GameplayEventData eventData)
        {
            if (!CommitCheck(handle, actorInfo))
            {
                EndAbility(handle, actorInfo);
                return;
            }

            var isTargeting = true;
            var task = WaitTargetData(handle, actorInfo, this, targetActor, GameplayTargetingConfirmationType.CustomMulti);
            task.onReceived += targetDataHandle =>
            {
                if (!isTargeting)
                {
                    return;
                }
                
                var targetData = targetDataHandle.Get(0);
                var actor = targetData.GetActor(0);
                if (actor == null)
                {
                    //ignore
                    return;
                }
                
                if (!CommitAbility(handle, actorInfo))
                {
                    EndAbility(handle, actorInfo);
                    return;
                }

                isTargeting = false;
                // var abilitySystemComponent = actorInfo.abilitySystemComponent;
                // abilitySystemComponent.RegisterGameplayTagEvent(RPGGameplayTags.Ability_Attack_Cooldown, GameplayTagEventType.NewOrRemoved, OnGameplayEffectTagCountChanged);
                
                var delayTask = AbilityTask_WaitDelay.WaitDelay(this, 0.5f);
                delayTask.onReceived += _ =>
                {
                    var actorAbilitySystemComponent = AbilitySystemHelper.GetAbilitySystemComponentFromActor(actor);
                    actorInfo.abilitySystemComponent.ApplyGameplayEffectToTarget(attackEffect, actorAbilitySystemComponent, GetAbilityLevel(handle, actorInfo));
                    EndAbility(handle, actorInfo);
                };
            };

            task.onCancelled += () =>
            {
                EndAbility(handle, actorInfo);
            };
        }
        
        private void OnGameplayEffectTagCountChanged(GameplayTag tag, int count)
        {
            if (count <= 0)
            {
                EndAbility(currentSpecHandle, currentActorInfo);
            }
        }
    }
}