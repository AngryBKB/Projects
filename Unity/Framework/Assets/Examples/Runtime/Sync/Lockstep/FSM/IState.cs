namespace Examples.Lockstep.FSM
{
    public interface IState
    {
        StateSystem system { get; set; }
        StateType type { get; }
        LFloat time { get; }
        void Enter();
        void Update(LFloat deltaTime);
        void Exit();
    }
}