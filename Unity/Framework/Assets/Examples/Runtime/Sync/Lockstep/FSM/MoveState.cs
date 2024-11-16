namespace Examples.Lockstep.FSM
{
    public class MoveState : StateBase
    {
        private LVector3 targetPosition;
        private LVector3 direction;
        
        public override StateType type
        {
            get
            {
                return StateType.Move;
            }
        }

        public override void Enter()
        {
            base.Enter();
            var world = (LockstepWorld) system.unit.world;
            var x = world.random.Next(-20000, 20000);
            var y = world.random.Next(-20000, 20000);
            targetPosition = new LVector3(new LFloat(x), 0, new LFloat(y));
            direction = (targetPosition - system.unit.transform.position).normalized;
            system.unit.transform.MoveDirection(direction);
        }

        public override void Tick()
        {
            base.Tick();
            var transform = system.unit.transform;
            var position = transform.position;
            var distance = LVector3.Distance(position, targetPosition);
            
            transform.MovePosition(position + direction * (system.unit.GetSpeed() * system.unit.world.deltaTime));

            if (LVector3.Distance(transform.position, position) >= distance)
            {
                system.ChangeState(StateType.Idle);
            }
        }
    }
}