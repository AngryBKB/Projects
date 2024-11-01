namespace Examples.Lockstep
{
    public class SprintCommand : CommandBase
    {
        public override int type
        {
            get
            {
                return (int) CommandType.Sprint;
            }
        }

        public StateInput stateInput
        {
            get;
            set;
        }
        
        public SprintCommand(int id, StateInput stateInput) : base(id)
        {
            this.stateInput = stateInput;
        }
    }
}