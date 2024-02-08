using Framework.GameplayTags;

namespace Framework.GameplayAbilities
{
    public class AbilityTask_WaitGameplayEvent : AbilityTask
    {
        private GameplayTag gameplayTag;
        private bool matchExact;
        private bool triggerOnce;

        public delegate void WaitGameplayEventDelegate(GameplayEventData payload);

        public event WaitGameplayEventDelegate eventReceived;
        
        public static AbilityTask_WaitGameplayEvent WaitGameplayEvent(GameplayAbility ability, GameplayTag gameplayTag, bool matchExact, bool triggerOnce)
        {
            var task = NewAbilityTask<AbilityTask_WaitGameplayEvent>(ability, nameof(AbilityTask_WaitGameplayEvent));

            task.gameplayTag = gameplayTag;
            task.matchExact = matchExact;
            task.triggerOnce = triggerOnce;
            return task;
        }

        protected override void OnActivate()
        {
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

        private void OnGameplayEventExplicity(GameplayEventData payload)
        {
            OnGameplayEventTagContainer(gameplayTag, payload);
        }

        private void OnGameplayEventTagContainer(GameplayTag matchingTag, GameplayEventData payload)
        {
            if (ShouldBroadcastAbilityTaskEvents() && eventReceived != null)
            {
                var eventData = payload;
                eventData.eventTag = matchingTag;
                eventReceived.Invoke(eventData);
            }
            
            if (triggerOnce)
            {
                EndTask();
            }
        }

        protected override void OnDestroy()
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
        }
    }
}