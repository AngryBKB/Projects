namespace Examples.Lockstep.FSM
{
    public class StateBase : IState
    {
        public StateSystem system
        {
            get;
            set;
        }

        public virtual StateType type
        {
            get;
        }

        public LFloat time
        {
            get;
            private set;
        }

        public virtual void Enter()
        {
            time = 0;
        }

        public virtual void Tick()
        {
            time += system.unit.world.deltaTime;
        }

        public virtual void Exit()
        {
        }
    }
}