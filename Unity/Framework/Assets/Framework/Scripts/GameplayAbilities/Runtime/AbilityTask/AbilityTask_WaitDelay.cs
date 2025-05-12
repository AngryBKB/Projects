namespace Framework.GameplayAbilities
{
    public class AbilityTask_WaitDelay : AbilityTask_WithCount
    {
        private float time;
        private float tickedTime;

        public event AbilityTaskEventReceived onReceived ;
        
        public static AbilityTask_WaitDelay WaitDelay(GameplayAbility gameplayAbility, float time, int triggerCount = 1)
        {
            var task = NewAbilityTask_WithCount<AbilityTask_WaitDelay>(gameplayAbility, nameof(AbilityTask_WaitDelay), triggerCount);
            task.tickingTask = true;
            task.time = time;
            return task;
        }

        protected override void OnTick(float deltaTime)
        {
            //base.OnTick(deltaTime);
            tickedTime += deltaTime;
            if (tickedTime > time)
            {
                OnTimeFinish();
            }
        }

        private void OnTimeFinish()
        {
            if (ShouldBroadcastAbilityTaskEvents())
            {
                AddOnceTriggeredCount();
                if (onReceived != null)
                {
                    onReceived.Invoke(triggeredCount);
                }

                CheckTriggerEnd();
            }
            
            tickedTime -= time;
        }

        public void ResetTime()
        {
            tickedTime = 0;
        }

        protected override void OnFinish()
        {
            time = 0;
            tickedTime = 0;
            onReceived = null;
            base.OnFinish();
        }
    }
}