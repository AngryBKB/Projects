using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples
{
    public abstract class RPGGameplayAbility : GameplayAbility
    {
        [Header("Activation")]
        public RPGAbilityActivationPolicy activationPolicy = RPGAbilityActivationPolicy.None;
        
        [Header("UI")]
        public string abilityName;
        public string description;
        public Sprite sprite;

        protected override void OnAvatarSet(GameplayAbilityActorInfo actorInfo, GameplayAbilitySpec spec)
        {
            base.OnAvatarSet(actorInfo, spec);
            if (activationPolicy == RPGAbilityActivationPolicy.OnSpawn && !spec.IsActive())
            {
                actorInfo.abilitySystemComponent.TryActivateAbility(spec.handle);
            }
        }
        
        protected static AbilityTask_WaitTargetData WaitTargetData(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, RPGGameplayAbility gameplayAbility, GameplayAbilityTargetActor targetActorClass, GameplayTargetingConfirmationType confirmationType)
        {
            var abilitySystemComponent = (RPGAbilitySystemComponent)actorInfo.abilitySystemComponent;
            if (abilitySystemComponent != null)
            {
                abilitySystemComponent.NotifyGameplayAbilityTargetingStart(handle);
            }
            
            var task = AbilityTask_WaitTargetData.WaitTargetData(gameplayAbility, targetActorClass, confirmationType);
            task.onCancelled += () =>
            {
                if (abilitySystemComponent != null)
                {
                    abilitySystemComponent.NotifyGameplayAbilityTargetingEnd(handle);
                }
            };
            
            return task;
        }

        protected override void OnDestroyFromInstance()
        {
            base.OnDestroyFromInstance();
            Clear();
        }

        protected override void OnEndAbility(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, bool wasCancelled)
        {
            var abilitySystemComponent = (RPGAbilitySystemComponent)actorInfo.abilitySystemComponent;
            if (abilitySystemComponent != null)
            {
                abilitySystemComponent.NotifyGameplayAbilityTargetingEnd(handle);
            }
            
            //base.OnEndAbility(handle, actorInfo, wasCancelled);
        }
    }
}