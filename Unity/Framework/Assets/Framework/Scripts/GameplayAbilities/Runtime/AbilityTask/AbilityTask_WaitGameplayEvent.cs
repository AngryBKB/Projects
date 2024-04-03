using Framework.GameplayTags;

namespace Framework.GameplayAbilities
{
    public delegate void WaitGameplayEventDelegate(in GameplayEventData payload);

    public class AbilityTask_WaitGameplayEvent : AbilityTask
    {
        private GameplayTag gameplayTag;
        private bool matchExact;

        public event WaitGameplayEventDelegate onReceived;
        
        public static AbilityTask_WaitGameplayEvent WaitGameplayEvent(GameplayAbility ability, GameplayTag gameplayTag, bool matchExact, int triggerCount = 1)
        {
            var task = NewAbilityTask<AbilityTask_WaitGameplayEvent>(ability, nameof(AbilityTask_WaitGameplayEvent), triggerCount);
            task.gameplayTag = gameplayTag;
            task.matchExact = matchExact;
            return task;
        }

        protected override void OnActivate()
        {
            base.OnActivate();
            var abilitySystemComponent = GetAbilitySystemComponent();
            if (abilitySystemComponent != null)
            {
                if (matchExact)
                {
                    abilitySystemComponent.RegisterGameplayEventExplicityEvent(gameplayTag, OnGameplayEventExplicity);
                }
                else
                {
                    using var tags = GameplayTagContainerPool.Get();
                    tags.AddTag(gameplayTag);
                    abilitySystemComponent.RegisterGameplayEventTagContainerEvent(tags, OnGameplayEventTagContainer);
                }
            }
        }

        private void OnGameplayEventExplicity(in GameplayEventData payload)
        {
            OnReceivedGameplayEvent(in payload);
        }

        private void OnGameplayEventTagContainer(in GameplayEventData payload)
        {
            OnReceivedGameplayEvent(in payload);
        }

        private void OnReceivedGameplayEvent(in GameplayEventData eventData)
        {
            if (ShouldBroadcastAbilityTaskEvents())
            {
                AddOnceTriggeredCount();
                if (onReceived != null)
                {
                    onReceived.Invoke(in eventData);
                }
            }

            CheckTriggerEnd();
        }

        protected override void OnFinish()
        {
            var abilitySystemComponent = GetAbilitySystemComponent();
            if (abilitySystemComponent != null)
            {
                if (matchExact)
                {
                    abilitySystemComponent.UnregisterGameplayEventExplicityEvent(gameplayTag, OnGameplayEventExplicity);
                }
                else
                {
                    using var tags = GameplayTagContainerPool.Get();
                    tags.AddTag(gameplayTag);
                    abilitySystemComponent.UnregisterGameplayEventTagContainerEvent(tags, OnGameplayEventTagContainer);
                }
            }

            gameplayTag = GameplayTag.Empty;
            matchExact = false;
            onReceived = null;
            base.OnFinish();
        }
    }
}