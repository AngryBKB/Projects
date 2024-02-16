namespace Framework.GameplayAbilities
{
    public class AbilityTask_WaitDelay : AbilityTask
    {
        private float time;
        private int count;
        private float tickedTime;
        private int tickedCount;

        public delegate void OnFinishDelegate();

        public event OnFinishDelegate onFinishEvent ;
        
        public static AbilityTask_WaitDelay WaitDelay(GameplayAbility gameplayAbility, float time, int count = 1)
        {
            var task = NewAbilityTask<AbilityTask_WaitDelay>(gameplayAbility, nameof(AbilityTask_WaitDelay));

            task.time = time;
            task.count = count;
            return task;
        }
        

        protected override void OnTick(float deltaTime)
        {
            tickedTime += time;
            if (tickedTime > time)
            {
                OnTimeFinish();
            }
        }

        private void OnTimeFinish()
        {
            if (ShouldBroadcastAbilityTaskEvents() && onFinishEvent != null)
            {
                onFinishEvent.Invoke();
            }

            tickedCount += 1;
            if (tickedCount >= count)
            {
                tickedTime -= time;
            }
            else
            {
                EndTask();
            }
        }
    }
}