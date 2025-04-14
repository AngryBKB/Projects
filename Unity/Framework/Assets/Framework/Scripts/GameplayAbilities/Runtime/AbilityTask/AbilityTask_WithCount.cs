namespace Framework.GameplayAbilities
{
    public abstract class AbilityTask_WithCount : AbilityTask
    {
        protected int triggerCount;
        protected int triggeredCount;

        public static T NewAbilityTask_WithCount<T>(GameplayAbility ability, string name = nameof(AbilityTask_WithCount), int triggerCount = 1) where T : AbilityTask_WithCount, new()
        {
            var task = NewAbilityTask<T>(ability, name);
            task.triggerCount = triggerCount;

            return task;
        }
        
        protected void AddOnceTriggeredCount()
        {
            triggeredCount += 1;
        }
        
        protected bool HasTriggerCount()
        {
            if (triggerCount <= 0)
            {
                return true;
            }

            return triggeredCount < triggerCount;
        }
        
        protected void CheckTriggerEnd()
        {
            if (!HasTriggerCount())
            {
                EndTask();
            }
        }

        protected override void OnDestroy()
        {
            triggerCount = 0;
            triggeredCount = 0;
            base.OnDestroy();
        }
    }
}