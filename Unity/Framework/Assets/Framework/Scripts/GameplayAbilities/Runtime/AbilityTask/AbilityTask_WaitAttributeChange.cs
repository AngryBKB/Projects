using System;

namespace Framework.GameplayAbilities
{
    public class AbilityTask_WaitAttributeChange : AbilityTask
    {
        private GameplayAttribute attribute;
        private WaitAttributeChangeComparison comparisonType = WaitAttributeChangeComparison.None;
        private float comparisonValue;

        private event AbilityTaskEventReceived onReceived;
        
        public static AbilityTask_WaitAttributeChange WaitAttributeChange(GameplayAbility gameplayAbility, GameplayAttribute attribute, int triggerCount = 1)
        {
            var task = NewAbilityTask<AbilityTask_WaitAttributeChange>(gameplayAbility, nameof(AbilityTask_WaitAttributeChange), triggerCount);
            task.attribute = attribute;
            return task;
        }

        public static AbilityTask_WaitAttributeChange WaitForAttributeChangeWithComparison(GameplayAbility gameplayAbility, GameplayAttribute attribute, WaitAttributeChangeComparison comparisonType, float comparisonValue, int triggerCount = 1)
        {
            var task = NewAbilityTask<AbilityTask_WaitAttributeChange>(gameplayAbility, nameof(AbilityTask_WaitAttributeChange), triggerCount);
            task.attribute = attribute;
            task.comparisonType = comparisonType;
            task.comparisonValue = comparisonValue;

            return task;
        }

        protected override void OnActivate()
        {
            base.OnActivate();
            if (attribute.IsValid())
            {
                var abilitySystemComponent = GetAbilitySystemComponent();
                if (abilitySystemComponent != null)
                {
                    abilitySystemComponent.RegisterGameplayAttributeValueChangedEvent(attribute, OnGameplayAttributeChanged);
                }
            }
        }

        private void OnGameplayAttributeChanged(in GameplayAttributeValueChangedData data)
        {
            var newValue = data.newValue;
            var passedComparison = true;
            switch (comparisonType)
            {
                case WaitAttributeChangeComparison.None:
                    break;
                case WaitAttributeChangeComparison.GreaterThan:
                    passedComparison = newValue > comparisonValue;
                    break;
                case WaitAttributeChangeComparison.LessThan:
                    passedComparison = newValue < comparisonValue;
                    break;
                case WaitAttributeChangeComparison.GreaterThanOrEqualTo:
                    passedComparison = newValue >= comparisonValue;
                    break;
                case WaitAttributeChangeComparison.LessThanOrEqualTo:
                    passedComparison = newValue <= comparisonValue;
                    break;
                case WaitAttributeChangeComparison.NotEqualTo:
                    passedComparison = !AbilitySystemHelper.IsNearlyEqual(newValue, comparisonValue);
                    break;
                case WaitAttributeChangeComparison.ExactlyEqualTo:
                    passedComparison = AbilitySystemHelper.IsNearlyEqual(newValue, comparisonValue);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            if (passedComparison)
            {
                if (ShouldBroadcastAbilityTaskEvents())
                {
                    AddOnceTriggeredCount();
                    if (onReceived != null)
                    {
                        onReceived.Invoke(triggeredCount);
                    }
                }

                CheckTriggerEnd();
            }
        }

        protected override void OnFinish()
        {
            if (attribute.IsValid())
            {
                var abilitySystemComponent = GetAbilitySystemComponent();
                if (abilitySystemComponent != null)
                {
                    abilitySystemComponent.UnregisterGameplayAttributeValueChangedEvent(attribute, OnGameplayAttributeChanged);
                }
                
                attribute = GameplayAttribute.empty;
            }

            comparisonType = WaitAttributeChangeComparison.None;
            comparisonValue = 0;
            onReceived = null;
            base.OnFinish();
        }
    }
    
    public enum WaitAttributeChangeComparison
    {
        None,
        GreaterThan,
        LessThan,
        GreaterThanOrEqualTo,
        LessThanOrEqualTo,
        NotEqualTo,
        ExactlyEqualTo,
    }
}