namespace Examples.Lockstep.FSM
{
    public class IdleState : StateBase
    {
        private LFloat targetTime;
        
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
            
            var world = (LockstepWorld) system.unit.world;
            targetTime = (world.random.NextFloat01() + 1) * new LFloat(2000);
        }

        public override void Tick()
        {
            base.Tick();
            if (time >= targetTime)
            {
                system.ChangeState(StateType.Move);
            }
        }
    }
}