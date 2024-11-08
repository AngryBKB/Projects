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
            protected set;
        }

        public virtual void Enter()
        {
            time = 0;
        }

        public virtual void Update(LFloat deltaTime)
        {
            time += deltaTime;
        }

        public virtual void Exit()
        {
        }
    }
}