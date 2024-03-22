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
            task.tickingTask = true;
            task.time = time;
            task.count = count;
            return task;
        }

        protected override void OnTick(float deltaTime)
        {
            base.OnTick(deltaTime);
            tickedTime += deltaTime;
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

        protected override void OnDispose()
        {
            time = 0;
            count = 1;
            tickedTime = 0;
            tickedCount = 0;
            base.OnDispose();
        }

        protected override void OnDestroy()
        {
            onFinishEvent = null;
            base.OnDestroy();
        }
    }
}