namespace Examples.Lockstep.FSM
{
    public class IdleState : StateBase
    {
        private int targetTime;
        
        public override StateType type
        {
            get
            {
                return StateType.Idle;
            }
        }

        public override void Enter()
        {
            base.Enter();
            targetTime = LockstepManager.instance.world.random.Next(1, 5);
        }

        public override void Update(LFloat deltaTime)
        {
            base.Update(deltaTime);
            if (time >= targetTime)
            {
                system.ChangeState(StateType.Move);
            }
        }
    }
}