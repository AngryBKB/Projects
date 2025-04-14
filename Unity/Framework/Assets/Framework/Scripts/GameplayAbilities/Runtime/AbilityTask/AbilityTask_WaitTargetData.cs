using System;
using Object = UnityEngine.Object;

namespace Framework.GameplayAbilities
{
    public class AbilityTask_WaitTargetData : AbilityTask
    {
        private GameplayAbilityTargetActor targetActorClass;
        private GameplayAbilityTargetActor targetActor;
        private GameplayTargetingConfirmationType confirmationType;

        public Action<GameplayAbilityTargetDataHandle> onReceived;
        public Action onCancelled;
        
        public static AbilityTask_WaitTargetData WaitTargetData(GameplayAbility gameplayAbility, GameplayAbilityTargetActor targetActorClass, GameplayTargetingConfirmationType confirmationType)
        {
            var task = NewAbilityTask<AbilityTask_WaitTargetData>(gameplayAbility, nameof(AbilityTask_WaitTargetData));
            task.targetActorClass = targetActorClass;
            task.confirmationType = confirmationType;
            return task;
        }

        public static AbilityTask_WaitTargetData WaitTargetDataUsingActor(GameplayAbility gameplayAbility, GameplayAbilityTargetActor targetActor, GameplayTargetingConfirmationType confirmationType)
        {
            var task = NewAbilityTask<AbilityTask_WaitTargetData>(gameplayAbility, nameof(AbilityTask_WaitTargetData));
            task.targetActor = targetActor;
            task.confirmationType = confirmationType;
            return task;
        }

        protected override void OnActivate()
        {
            base.OnActivate();
            if (targetActorClass != null && targetActor == null)
            {
                targetActor = Object.Instantiate(targetActorClass);
            }

            if (targetActor != null)
            {
                InitializeTargetActor();
                targetActor.StartTargeting(ability);

                if (confirmationType == GameplayTargetingConfirmationType.Instant)
                {
                    targetActor.ConfirmTargeting();
                }
                else if (confirmationType == GameplayTargetingConfirmationType.UserConfirmed)
                {
                    
                }
            }
            else
            {
                EndTask();
            }
        }

        private void InitializeTargetActor()
        {
            targetActor.onTargetDataReady += OnTargetDataReadyCallback;
            targetActor.onCanceled += OnTargetDataCancelledCallback;

            if (abilitySystemComponent != null)
            {
                abilitySystemComponent.AddSpawnedTargetActor(targetActor);
            }
        }

        private void OnTargetDataReadyCallback(GameplayAbilityTargetDataHandle targetData)
        {
            if (ShouldBroadcastAbilityTaskEvents() && onReceived != null)
            {
                onReceived.Invoke(targetData);
            }

            if (confirmationType != GameplayTargetingConfirmationType.CustomMulti)
            {
                EndTask();
            }
        }

        private void OnTargetDataCancelledCallback()
        {
            if (ShouldBroadcastAbilityTaskEvents() && onCancelled != null)
            {
                onCancelled.Invoke();
            }
            
            EndTask();
        }

        protected override void OnFinish()
        {
            if (targetActor != null)
            {
                targetActor.onTargetDataReady -= OnTargetDataReadyCallback;
                targetActor.onCanceled -= OnTargetDataCancelledCallback;

                if (confirmationType == GameplayTargetingConfirmationType.UserConfirmed)
                {
                     
                }
                
                if (abilitySystemComponent != null)
                {
                    abilitySystemComponent.RemoveSpawnedTargetActor(targetActor);
                }
            }

            onReceived = null;
            onCancelled = null;
            base.OnFinish();
        }

        protected override void OnDestroy()
        {
            if (targetActor != null)
            {
                Object.Destroy(targetActor);
            }
            
            base.OnDestroy();
        }
    }
}