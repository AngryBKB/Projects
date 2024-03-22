using System;

namespace Framework.GameplayAbilities
{
    public class AbilityTask_WaitAttributeChange : AbilityTask
    {
        private GameplayAttribute attribute;
        private WaitAttributeChangeComparison comparisonType = WaitAttributeChangeComparison.None;
        private float comparisonValue;
        private bool triggerOnce;

        public delegate void WaitAttributeChangedDelegate();

        private event WaitAttributeChangedDelegate onChanged;
        
        public static AbilityTask_WaitAttributeChange WaitAttributeChange(GameplayAbility gameplayAbility, GameplayAttribute attribute, bool triggerOnce = true)
        {
            var task = NewAbilityTask<AbilityTask_WaitAttributeChange>(gameplayAbility, nameof(AbilityTask_WaitAttributeChange));
            task.attribute = attribute;
            task.triggerOnce = triggerOnce;
            return task;
        }

        public static AbilityTask_WaitAttributeChange WaitForAttributeChangeWithComparison(GameplayAbility gameplayAbility, GameplayAttribute attribute, WaitAttributeChangeComparison comparisonType, float comparisonValue, bool triggerOnce = true)
        {
            var task = NewAbilityTask<AbilityTask_WaitAttributeChange>(gameplayAbility, nameof(AbilityTask_WaitAttributeChange));
            task.attribute = attribute;
            task.triggerOnce = triggerOnce;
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
                    if (onChanged != null)
                    {
                        onChanged.Invoke();
                    }
                }
                
                if (triggerOnce)
                {
                    EndTask();
                }
            }
        }

        protected override void OnDispose()
        {
            comparisonType = WaitAttributeChangeComparison.None;
            comparisonValue = 0;
            triggerOnce = true;
            base.OnDispose();
        }

        protected override void OnDestroy()
        {
            if (attribute.IsValid())
            {
                var abilitySystemComponent = GetAbilitySystemComponent();
                if (abilitySystemComponent != null)
                {
                    abilitySystemComponent.UnregisterGameplayAttributeValueChangedEvent(attribute, OnGameplayAttributeChanged);
                }
            }

            onChanged = null;
            base.OnDestroy();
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